using ProductDB.DataAcces;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using TaskEntity = ProductDB.DataAcces.Tasks;
using ProductDB.DTOs;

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
            var usersById = _usersRepository.GetAll()
                .ToDictionary(user => user.UserID, user => user.Username);

            return _repository.GetProductTasks()
                .Select(task => new BackgroundTaskDto
                {
                    Id = task.Id,
                    Name = task.Name,
                    ProductName = task.Name,
                    Status = task.Status,
                    CreatedAt = task.CreatedAt,
                    ProcessedAt = task.Status == "completed" || task.Status == "error"
                    ?task.LastModified
                    : null,
                    ResultProductId = task.ResultProductId,
                    CreatedByName = usersById.TryGetValue(task.RequestedByUserId, out var username)
                        ? username
                        : null
                })
                .ToList();
        }

        public int CreateTask(BackgroundTaskCreateDto dto, string createdByName)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (!dto.UnitPrice.HasValue || !dto.UnitsInStock.HasValue)
                throw new ArgumentException("Indicá el precio y las unidades en stock.");

            var request = new ProductDB.DTOs.ProductCreationRequestDto
            {
                ProductName = dto.ProductName,
                Description = dto.ProductDescription,
                Rating = dto.Rating,
                UnitPrice = dto.UnitPrice.Value,
                UnitsInStock = dto.UnitsInStock.Value,
                NewCategory = new NewCategoryDto
                {
                    CategoryName = dto.CategoryName,
                    Description = dto.CategoryDescription
                },
                NewSupplier = new NewSupplierDto
                {
                    SupplierName = dto.SupplierName,
                    ContactName = dto.SupplierContactName,
                    ContactTitle = dto.SupplierContactTitle,
                    Phone = dto.SupplierPhone,
                    Address = dto.SupplierAddress,
                    City = dto.SupplierCity,
                    Country = dto.SupplierCountry
                }
            };

            return _repository.CreateProductTask(request, ResolveUserId(createdByName));
        }

        private int ResolveUserId(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("No se pudo identificar al solicitante.");

            var matches = _usersRepository.GetAll()
                .Where(user => user.Email == name || user.Username == name)
                .Select(user => user.UserID)
                .Take(2)
                .ToList();

            if (matches.Count != 1)
                throw new InvalidOperationException(
                    "La cuenta debe estar asociada a un único usuario de ProductDB.");

            return matches[0];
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