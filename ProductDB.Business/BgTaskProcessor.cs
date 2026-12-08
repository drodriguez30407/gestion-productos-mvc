using ProductDB.DataAcces;
using ProductDB.Models;
using System;
using System.Linq;
using TaskEntity = ProductDB.DataAcces.Tasks;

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
            RecoverInterruptedTasks();
          
            _timer = new System.Threading.Timer(OnTick, null, 0, System.Threading.Timeout.Infinite);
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
            while (!_stopped)
            {
                int? taskId = ClaimNextTask();
                if (taskId == null)
                {
                    break;
                }
                ExecuteTask(taskId.Value);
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

        private void ExecuteTask(int taskId)
        {
            try
            {
                ProductCreationRequestDto request;
                using (var ctx = new ProductDBEntities())
                {
                    var task = ctx.Set<TaskEntity>().Find(taskId);
                    if (task == null)
                    {
                        return;
                    }
                    request = ToRequest(task);
                }

              
                var result = _factoryProvider().CreateProduct(request, "BackgroundTask #" + taskId);
                MarkCompleted(taskId, result);
            }
            catch (Exception ex)
            {
                MarkError(taskId, ex);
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
                    MarkError(id, new InvalidOperationException("La aplicacion se detuvo mientras la tarea se estaba ejecutando"));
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