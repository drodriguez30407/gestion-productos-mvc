namespace CasoPractico2.Library.Dtos;

/// <summary>
/// Todos los datos necesarios para crear un producto y sus dependencias.
/// Es el contrato entre la tarea (Tasks) y el Factory: el worker lee la tarea,
/// arma este objeto y se lo entrega al Factory.
/// </summary>
public class ProductCreationRequest
{
    // Product
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Rating { get; set; }

    // Category (se asocia si ya existe por nombre, si no se crea)
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryDescription { get; set; }

    // Supplier (se asocia si ya existe por nombre, si no se crea)
    public string SupplierName { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? ContactTitle { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    // Inventory
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }

    /// <summary>Usuario o proceso que originó la creación (auditoría). Ej: el creador de la tarea.</summary>
    public string? RequestedBy { get; set; }
}
