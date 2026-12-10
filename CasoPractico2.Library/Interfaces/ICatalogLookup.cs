using CasoPractico2.Library.Dtos;

namespace CasoPractico2.Library.Interfaces;

/// <summary>Búsquedas por nombre para decidir si se crea o se asocia.</summary>
public interface ICatalogLookup
{
    Task<CategoryDto?> FindCategoryByNameAsync(string name);
    Task<SupplierDto?> FindSupplierByNameAsync(string name);
}
