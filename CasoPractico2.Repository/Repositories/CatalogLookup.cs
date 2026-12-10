using CasoPractico2.Library.Dtos;
using CasoPractico2.Library.Interfaces;
using CasoPractico2.Repository.Data;
using CasoPractico2.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico2.Repository.Repositories;

public class CatalogLookup : ICatalogLookup
{
    private readonly ProductDbContext _context;
    public CatalogLookup(ProductDbContext context) => _context = context;

    // La comparación usa la collation de la BD (por defecto no distingue mayúsculas).
    public async Task<CategoryDto?> FindCategoryByNameAsync(string name)
    {
        var e = await _context.Set<Category>().AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryName == name);
        return e == null ? null : new CategoryDto
        {
            CategoryId = e.CategoryId,
            CategoryName = e.CategoryName,
            Description = e.Description,
            LastModified = e.LastModified,
            ModifiedBy = e.ModifiedBy
        };
    }

    public async Task<SupplierDto?> FindSupplierByNameAsync(string name)
    {
        var e = await _context.Set<Supplier>().AsNoTracking()
            .FirstOrDefaultAsync(s => s.SupplierName == name);
        return e == null ? null : new SupplierDto
        {
            SupplierId = e.SupplierId,
            SupplierName = e.SupplierName,
            ContactName = e.ContactName,
            ContactTitle = e.ContactTitle,
            Phone = e.Phone,
            Address = e.Address,
            City = e.City,
            Country = e.Country,
            LastModified = e.LastModified,
            ModifiedBy = e.ModifiedBy
        };
    }
}
