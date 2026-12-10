using ProductDB.DataAcces;
using ProductDB.Models;
using System;
using System.Linq;
using TaskEntity = ProductDB.DataAcces.Tasks;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using ProductDB.Repositories;


namespace ProductDB.Business
{
   
    public class BackgroundTaskProcessor
    {
        private readonly Func<IProductFactory> _factoryProvider;
        private readonly int _intervalMs;
        private System.Threading.Timer _timer;
        private int _isRunning;
        private volatile bool _stopped;

        public BackgroundTaskProcessor(Func<IProductFactory> factoryProvider, int intervalSeconds = 10)
        {
            if (factoryProvider == null)
            {
                throw new ArgumentNullException("factoryProvider");
            }
            _factoryProvider = factoryProvider;
            _intervalMs = intervalSeconds * 1000;
        }

        public void Start()
        {
            _stopped = false;

            _timer = new System.Threading.Timer(
                OnTick,
                null,
                System.Threading.Timeout.Infinite,
                System.Threading.Timeout.Infinite);

            _timer.Change(0, System.Threading.Timeout.Infinite);
        }

        public void Stop()
        {
            _stopped = true;
            if (_timer != null)
            {
                _timer.Dispose();
            }
        }

        private void OnTick(object state)
        {
            if (System.Threading.Interlocked.CompareExchange(ref _isRunning, 1, 0) != 0)
            {
                return;
            }

            try
            {
                ProcessPendingTasks();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("BackgroundTaskProcessor: " + ex);
            }
            finally
            {
                System.Threading.Interlocked.Exchange(ref _isRunning, 0);
                if (!_stopped)
                {
                    try { _timer.Change(_intervalMs, System.Threading.Timeout.Infinite); }
                    catch (ObjectDisposedException) { }
                }
            }
        }

        private void ProcessPendingTasks()
        {
            using (var context = new ProductDBEntities())
            {
                context.Database.Connection.Open();

                const string acquireLock = @"
            DECLARE @Result int;

            EXEC @Result = sys.sp_getapplock
                @Resource = N'ProductDB.ProductCreationQueue',
                @LockMode = N'Exclusive',
                @LockOwner = N'Session',
                @LockTimeout = 0;

            SELECT @Result;";

                var lockResult = context.Database.SqlQuery<int>(acquireLock).Single();

                if (lockResult == -1)
                    return;

                if (lockResult < 0)
                {
                    throw new InvalidOperationException(
                        "No se pudo obtener el bloqueo de la cola: " + lockResult);
                }

                try
                {
                    context.Database.ExecuteSqlCommand(@"
                UPDATE dbo.Tasks
                SET Status = N'new',
                    LastModified = GETUTCDATE()
                WHERE TaskType = N'product_creation'
                  AND Status = N'in progress';");

                    var repository = new TaskRepository(context);

                    while (!_stopped)
                    {
                        var task = repository.TryClaimNextProductTask();

                        if (task == null)
                            break;

                        ExecuteTask(repository, task);
                    }
                }
                finally
                {
                    context.Database.ExecuteSqlCommand(
                        System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction,
                        @"EXEC sys.sp_releaseapplock
                    @Resource = N'ProductDB.ProductCreationQueue',
                    @LockOwner = N'Session';");
                }
            }
        }

        private int? ClaimNextTask()
        {
            const string sql = @"
;WITH NextTask AS (
    SELECT TOP (1) Id, Status, LastModified
    FROM dbo.Tasks WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE Status = 'new'
    ORDER BY CreatedAt ASC, Id ASC
)
UPDATE NextTask
SET Status = 'in progress', LastModified = GETDATE()
OUTPUT inserted.Id;";

            using (var ctx = new ProductDBEntities())
            {
                var ids = ctx.Database.SqlQuery<int>(sql).ToList();
                return ids.Count > 0 ? ids[0] : (int?)null;
            }
        }

        private static ProductDB.DTOs.ProductCreationRequestDto ReadRequest(string payloadJson)
        {
            if (string.IsNullOrWhiteSpace(payloadJson))
                throw new InvalidOperationException("La tarea no contiene datos del producto.");

            var serializer = new DataContractJsonSerializer(
                typeof(ProductDB.DTOs.ProductCreationRequestDto));

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(payloadJson)))
            {
                var request = serializer.ReadObject(stream)
                    as ProductDB.DTOs.ProductCreationRequestDto;

                if (request == null)
                    throw new InvalidOperationException("Los datos de la tarea no son válidos.");

                return request;
            }
        }

        private static ProductDB.Models.ProductCreationRequestDto ToFactoryRequest(
    ProductDB.DTOs.ProductCreationRequestDto request)
        {
            var category = request.NewCategory;
            var supplier = request.NewSupplier;

            return new ProductDB.Models.ProductCreationRequestDto
            {
                ProductName = request.ProductName,
                ProductDescription = request.Description,
                Rating = request.Rating,
                UnitPrice = request.UnitPrice,
                UnitsInStock = request.UnitsInStock,
                CategoryName = category?.CategoryName,
                CategoryDescription = category?.Description,
                SupplierName = supplier?.SupplierName,
                SupplierContactName = supplier?.ContactName,
                SupplierContactTitle = supplier?.ContactTitle,
                SupplierPhone = supplier?.Phone,
                SupplierAddress = supplier?.Address,
                SupplierCity = supplier?.City,
                SupplierCountry = supplier?.Country
            };
        }


        private void ExecuteTask(
    TaskRepository repository,
    ProductDB.DTOs.ProductTaskDto task)
        {
            try
            {
                var savedRequest = ReadRequest(task.PayloadJson);
                var factoryRequest = ToFactoryRequest(savedRequest);

                _factoryProvider().CreateProduct(
                    factoryRequest,
                    "BackgroundTask #" + task.Id,
                    (ctx, productId) =>
                    {
                        var transactionRepository = new TaskRepository(ctx);

                        if (!transactionRepository.CompleteProductTask(task.Id, productId))
                        {
                            throw new InvalidOperationException(
                                "No se pudo completar la tarea #" + task.Id);
                        }
                    });
            }
            catch (Exception ex)
            {
                repository.FailProductTask(task.Id, GetDeepestMessage(ex));
            }
        }

        private void MarkCompleted(int taskId, ProductCreationResultDto result)
        {
            using (var ctx = new ProductDBEntities())
            {
                var task = ctx.Set<TaskEntity>().Find(taskId);
                if (task == null)
                {
                    return;
                }
                task.Status = BackgroundTaskStatus.Completed;
                task.ProcessedAt = DateTime.Now;
                task.LastModified = DateTime.Now;
                task.ErrorMessage = null;
                task.ResultProductId = result != null ? result.ProductId : (int?)null;
                ctx.SaveChanges();
            }
        }

      
        private void MarkError(int taskId, Exception ex)
        {
            try
            {
                using (var ctx = new ProductDBEntities())
                {
                    var task = ctx.Set<TaskEntity>().Find(taskId);
                    if (task == null)
                    {
                        return;
                    }

                    string detail = GetDeepestMessage(ex);

                    task.Status = BackgroundTaskStatus.Error;
                    task.ErrorMessage = Truncate(detail, 1000);
                    task.ProcessedAt = DateTime.Now;
                    task.LastModified = DateTime.Now;

                    ctx.Set<Notifications>().Add(new Notifications
                    {
                        user_id = task.CreatedByUserId ?? BackgroundTaskManager.DefaultNotificationUserId,
                        message = Truncate("Error en tarea #" + task.Id + " (" + task.Name + "): " + detail, 255),
                        is_read = false,
                        created_at = DateTime.Now
                    });

                    ctx.SaveChanges();
                }
            }
            catch (Exception inner)
            {
                System.Diagnostics.Trace.TraceError("No se pudo registrar el error de la tarea " + taskId + ": " + inner);
            }
        }

       
        private void RecoverInterruptedTasks()
        {
            try
            {
                int[] ids;
                using (var ctx = new ProductDBEntities())
                {
                    ids = ctx.Set<TaskEntity>()
                        .Where(t => t.Status == BackgroundTaskStatus.InProgress)
                        .Select(t => t.Id)
                        .ToArray();
                }

                foreach (int id in ids)
                {
                    MarkError(id, new InvalidOperationException("La aplicación se detuvo mientras la tarea se estaba ejecutando."));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("RecoverInterruptedTasks: " + ex);
            }
        }

        private static ProductCreationRequestDto ToRequest(TaskEntity t)
        {
            return new ProductCreationRequestDto
            {
                ProductName = t.ProductName,
                ProductDescription = t.ProductDescription,
                Rating = t.Rating,
                UnitPrice = t.UnitPrice,
                UnitsInStock = t.UnitsInStock,
                CategoryName = t.CategoryName,
                CategoryDescription = t.CategoryDescription,
                SupplierName = t.SupplierName,
                SupplierContactName = t.SupplierContactName,
                SupplierContactTitle = t.SupplierContactTitle,
                SupplierPhone = t.SupplierPhone,
                SupplierAddress = t.SupplierAddress,
                SupplierCity = t.SupplierCity,
                SupplierCountry = t.SupplierCountry
            };
        }

        private static string GetDeepestMessage(Exception ex)
        {
            
            if (ex is ProductFactoryException)
            {
                return ex.Message;
            }

            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
            }
            return ex.Message;
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= max)
            {
                return value;
            }
            return value.Substring(0, max);
        }
    }
}