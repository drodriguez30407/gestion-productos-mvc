using ProductDB.DataAcces;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using TaskEntity = ProductDB.DataAcces.Tasks;

namespace ProductDB.Business
{
    
    public class BackgroundTaskManager
    {
       
        public const int DefaultNotificationUserId = 1;

        private readonly TaskRepository _repository;
        private readonly UsersRepository _usersRepository;

        public BackgroundTaskManager()
        {
            _repository = new TaskRepository();
            _usersRepository = new UsersRepository();
        }

        public IEnumerable<BackgroundTaskDto> GetAllTasks()
        {
            return _repository.GetAll()
                .OrderByDescending(t => t.Id)
                .Select(ToDto)
                .ToList();
        }

       
        public int CreateTask(BackgroundTaskCreateDto dto, string createdByName)
        {
            if (dto == null)
            {
                throw new ArgumentNullException("dto");
            }

            var now = DateTime.Now;
            var entity = new TaskEntity
            {
                Name = dto.Name,
                Description = dto.Description,
                Status = BackgroundTaskStatus.New,
                CreatedAt = now,
                LastModified = now,
                ModifiedBy = createdByName,
                CreatedByName = createdByName,
                CreatedByUserId = ResolveUserId(createdByName),

                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                Rating = dto.Rating,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                CategoryName = dto.CategoryName,
                CategoryDescription = dto.CategoryDescription,
                SupplierName = dto.SupplierName,
                SupplierContactName = dto.SupplierContactName,
                SupplierContactTitle = dto.SupplierContactTitle,
                SupplierPhone = dto.SupplierPhone,
                SupplierAddress = dto.SupplierAddress,
                SupplierCity = dto.SupplierCity,
                SupplierCountry = dto.SupplierCountry
            };

            _repository.Add(entity);
            return entity.Id;
        }

        private int ResolveUserId(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var user = _usersRepository.GetAll()
                    .FirstOrDefault(u => u.Email == name || u.Username == name);
                if (user != null)
                {
                    return user.UserID;
                }
            }
            return DefaultNotificationUserId;
        }

        private static BackgroundTaskDto ToDto(TaskEntity t)
        {
            return new BackgroundTaskDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Status = t.Status,
                ProductName = t.ProductName,
                CreatedByName = t.CreatedByName,
                CreatedAt = t.CreatedAt,
                ProcessedAt = t.ProcessedAt,
                ErrorMessage = t.ErrorMessage,
                ResultProductId = t.ResultProductId
            };
        }
    }
}