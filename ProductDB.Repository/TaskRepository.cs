using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using ProductDB.DataAcces;
using ProductDB.DTOs;
using ProductDB.Repository;

namespace ProductDB.Repositories
{
    public class TaskRepository : RepositoryBase<Tasks>
    {
        public TaskRepository()
        {
        }

        public TaskRepository(ProductDBEntities context) : base(context)
        {
        }

        public IEnumerable<Tasks> MyTasks()
        {
            return _context.Set<Tasks>().ToList();
        }

        public int CreateProductTask(
            ProductCreationRequestDto request,
            int requestedByUserId)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (requestedByUserId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(requestedByUserId));
            }

            string productName = request.ProductName?.Trim();

            if (string.IsNullOrEmpty(productName) || productName.Length > 255)
            {
                throw new ArgumentException(
                    "El nombre del producto es obligatorio y admite hasta 255 caracteres.",
                    nameof(request));
            }

            var serializer = new DataContractJsonSerializer(
                typeof(ProductCreationRequestDto));

            string payloadJson;

            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, request);
                payloadJson = Encoding.UTF8.GetString(stream.ToArray());
            }

            const string sql = @"
                INSERT INTO dbo.Tasks
                    (Name, Status, CreatedAt, TaskType, PayloadJson, RequestedByUserId)
                OUTPUT INSERTED.Id
                VALUES
                    (@Name, N'new', GETUTCDATE(), N'product_creation',
                     @PayloadJson, @RequestedByUserId);";

            return _context.Database.SqlQuery<int>(
                sql,
                new SqlParameter("@Name", SqlDbType.NVarChar, 255)
                {
                    Value = productName
                },
                new SqlParameter("@PayloadJson", SqlDbType.NVarChar, -1)
                {
                    Value = payloadJson
                },
                new SqlParameter("@RequestedByUserId", SqlDbType.Int)
                {
                    Value = requestedByUserId
                }).Single();
        }

        public IReadOnlyList<ProductTaskDto> GetProductTasks()
        {
            const string sql = @"
                SELECT Id, Name, Status, CreatedAt, LastModified, PayloadJson, RequestedByUserId, ResultProductId
                FROM dbo.Tasks
                WHERE TaskType = N'product_creation'
                ORDER BY CreatedAt DESC, Id DESC;";

            return _context.Database.SqlQuery<ProductTaskDto>(sql).ToList();
        }

        public ProductTaskDto TryClaimNextProductTask()
        {
            const string sql = @"
        ;WITH NextTask AS
        (
            SELECT TOP (1)
                Id, Name, Status, CreatedAt, PayloadJson,
                RequestedByUserId, LastModified, ResultProductId
            FROM dbo.Tasks WITH (UPDLOCK)
            WHERE TaskType = N'product_creation'
              AND Status = N'new'
            ORDER BY CreatedAt, Id
        )
        UPDATE NextTask
        SET Status = N'in progress',
            LastModified = GETUTCDATE()
        OUTPUT
            inserted.Id,
            inserted.Name,
            inserted.Status,
            inserted.CreatedAt,
            inserted.PayloadJson,
            inserted.RequestedByUserId,
            inserted.LastModified,
            inserted.ResultProductId;";

            return _context.Database
                .SqlQuery<ProductTaskDto>(sql)
                .SingleOrDefault();
        }

        public bool CompleteProductTask(int taskId, int? productId = null)
        {
            const string sql = @"
        UPDATE dbo.Tasks
        SET Status = N'completed',
            LastModified = GETUTCDATE(),
            ResultProductId = @ProductId
        WHERE Id = @TaskId
          AND TaskType = N'product_creation'
          AND Status = N'in progress';

        SELECT @@ROWCOUNT;";

            var id = new SqlParameter("@TaskId", SqlDbType.Int)
            {
                Value = taskId
            };

            var resultId = new SqlParameter("@ProductId", SqlDbType.Int)
            {
                Value = (object)productId ?? DBNull.Value
            };

            return _context.Database.SqlQuery<int>(sql, id, resultId).Single() == 1;
        }

        public bool FailProductTask(int taskId, string errorMessage)
        {
            string detail = string.IsNullOrWhiteSpace(errorMessage)
                ? "Error de ejecución."
                : errorMessage.Trim();

            string message = $"Tarea {taskId}: {detail}";

            if (message.Length > 255)
            {
                int length = char.IsHighSurrogate(message[254]) ? 254 : 255;
                message = message.Substring(0, length);
            }

            const string sql = @"
                DECLARE @FailedTask TABLE (UserId int NOT NULL);

                UPDATE dbo.Tasks
                SET Status = N'error',
                    LastModified = GETUTCDATE()
                OUTPUT inserted.RequestedByUserId INTO @FailedTask (UserId)
                WHERE Id = @TaskId
                  AND TaskType = N'product_creation'
                  AND Status = N'in progress';

                SET @Changed = @@ROWCOUNT;

                INSERT INTO dbo.Notifications
                    (user_id, message, is_read, created_at)
                SELECT UserId, @Message, 0, GETUTCDATE()
                FROM @FailedTask;";

            var changed = new SqlParameter("@Changed", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            _context.Database.ExecuteSqlCommand(
                TransactionalBehavior.EnsureTransaction,
                sql,
                new SqlParameter("@TaskId", SqlDbType.Int) { Value = taskId },
                new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Value = message },
                changed);

            return (int)changed.Value == 1;
        }
    }
}