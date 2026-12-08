using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductDB.Models
{
    
    public static class BackgroundTaskStatus
    {
        public const string New = "new";
        public const string InProgress = "in progress";
        public const string Completed = "completed";
        public const string Error = "error";
    }

    public class BackgroundTaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string ProductName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string ErrorMessage { get; set; }
        public int? ResultProductId { get; set; }
    }


    public class BackgroundTaskCreateDto
    {
        [Display(Name = "Nombre de la tarea")]
        [Required(ErrorMessage = "El nombre de la tarea es obligatorio")]
        [StringLength(255)]
        public string Name { get; set; }

        [Display(Name = "Descripción de la tarea")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Display(Name = "Nombre del producto")]
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(255)]
        public string ProductName { get; set; }

        [Display(Name = "Descripción del producto")]
        [StringLength(1000)]
        public string ProductDescription { get; set; }

        [Display(Name = "Calificación (0 a 5)")]
        [Range(0.0, 5.0, ErrorMessage = "La calificación debe estar entre 0 y 5")]
        public decimal? Rating { get; set; }

  
        [Display(Name = "Precio unitario")]
        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.0, 99999999.99, ErrorMessage = "Precio fuera de rango")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "Unidades en stock")]
        [Required(ErrorMessage = "Las unidades en stock son obligatorias")]
        [Range(0, int.MaxValue, ErrorMessage = "Las unidades deben ser 0 o más")]
        public int? UnitsInStock { get; set; }


        [Display(Name = "Nombre de la categoría")]
        [Required(ErrorMessage = "La categoría es obligatoria")]
        [StringLength(255)]
        public string CategoryName { get; set; }

        [Display(Name = "Descripción de la categoría")]
        [StringLength(1000)]
        public string CategoryDescription { get; set; }

        [Display(Name = "Nombre del proveedor")]
        [Required(ErrorMessage = "El proveedor es obligatorio")]
        [StringLength(255)]
        public string SupplierName { get; set; }

        [Display(Name = "Contacto")]
        [StringLength(255)]
        public string SupplierContactName { get; set; }

        [Display(Name = "Cargo del contacto")]
        [StringLength(255)]
        public string SupplierContactTitle { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(255)]
        public string SupplierPhone { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(1000)]
        public string SupplierAddress { get; set; }

        [Display(Name = "Ciudad")]
        [StringLength(255)]
        public string SupplierCity { get; set; }

        [Display(Name = "País")]
        [StringLength(255)]
        public string SupplierCountry { get; set; }
    }


    public class BackgroundTaskIndexDto
    {
        public List<BackgroundTaskDto> Tasks { get; set; }
        public BackgroundTaskCreateDto Form { get; set; }
        public bool CanCreate { get; set; }

        public BackgroundTaskIndexDto()
        {
            Tasks = new List<BackgroundTaskDto>();
            Form = new BackgroundTaskCreateDto();
        }
    }

    public class ProductCreationRequestDto
    {
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal? Rating { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? UnitsInStock { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public string SupplierName { get; set; }
        public string SupplierContactName { get; set; }
        public string SupplierContactTitle { get; set; }
        public string SupplierPhone { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierCity { get; set; }
        public string SupplierCountry { get; set; }
    }

    public class ProductCreationResultDto
    {
        public int ProductId { get; set; }
        public int InventoryId { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
    }
}