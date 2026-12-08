using CasoPractico2.Library.Dtos;
using CasoPractico2.Library.Exceptions;
using CasoPractico2.Library.Interfaces;

namespace CasoPractico2.Business.Factories;

/// <summary>
/// Centraliza la creación de un producto y todas sus dependencias.
/// No sabe nada de tareas ni de colas: recibe un request y devuelve un resultado.
/// </summary>
public class ProductFactory : IProductFactory
{
    private const string DefaultActor = "BackgroundTask";

    private readonly IUnitOfWork _uow;
    private readonly ICatalogLookup _lookup;
    private readonly IRepository<CategoryDto> _categories;
    private readonly IRepository<SupplierDto> _suppliers;
    private readonly IRepository<ProductDto> _products;
    private readonly IRepository<InventoryDto> _inventories;

    public ProductFactory(
        IUnitOfWork uow,
        ICatalogLookup lookup,
        IRepository<CategoryDto> categories,
        IRepository<SupplierDto> suppliers,
        IRepository<ProductDto> products,
        IRepository<InventoryDto> inventories)
    {
        _uow = uow;
        _lookup = lookup;
        _categories = categories;
        _suppliers = suppliers;
        _products = products;
        _inventories = inventories;
    }

    public async Task<ProductCreationResult> CreateAsync(ProductCreationRequest request, CancellationToken ct = default)
    {
        Validate(request);
        var actor = string.IsNullOrWhiteSpace(request.RequestedBy) ? DefaultActor : request.RequestedBy!.Trim();

        // Si algo lanza antes de CommitAsync, el scope hace rollback al liberarse.
        await using var tx = await _uow.BeginTransactionAsync(ct);
        try
        {
            // 1 y 2. Dependencias: crear o asociar
            var (category, categoryCreated) = await GetOrCreateCategoryAsync(request, actor);
            var (supplier, supplierCreated) = await GetOrCreateSupplierAsync(request, actor);

            // 3. Producto (aún sin inventario)
            var product = await _products.CreateAsync(new ProductDto
            {
                ProductName = request.ProductName.Trim(),
                Description = request.Description,
                Rating = request.Rating,
                CategoryId = category.CategoryId,
                SupplierId = supplier.SupplierId,
                ModifiedBy = actor,
                CreatedBy = Truncate(actor, 100)
            });

            // 4 y 5. Inventario con el ProductId recién generado
            var inventory = await _inventories.CreateAsync(new InventoryDto
            {
                UnitPrice = request.UnitPrice,
                UnitsInStock = request.UnitsInStock,
                ProductId = product.ProductId,
                ModifiedBy = actor
            });

            // Enlace inverso: Products.InventoryID
            product.InventoryId = inventory.InventoryId;
            if (!await _products.UpdateAsync(product))
                throw new ProductFactoryException("No se pudo enlazar el inventario con el producto recién creado.");

            await tx.CommitAsync(ct);

            return new ProductCreationResult
            {
                ProductId = product.ProductId,
                InventoryId = inventory.InventoryId,
                CategoryId = category.CategoryId,
                SupplierId = supplier.SupplierId,
                CategoryWasCreated = categoryCreated,
                SupplierWasCreated = supplierCreated
            };
        }
        catch (ProductFactoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ProductFactoryException(
                $"No se pudo crear el producto '{request.ProductName}': {ex.Message}", ex);
        }
    }

    private async Task<(CategoryDto Dto, bool Created)> GetOrCreateCategoryAsync(ProductCreationRequest r, string actor)
    {
        var name = r.CategoryName.Trim();
        var existing = await _lookup.FindCategoryByNameAsync(name);
        if (existing != null) return (existing, false);

        var created = await _categories.CreateAsync(new CategoryDto
        {
            CategoryName = name,
            Description = r.CategoryDescription,
            ModifiedBy = actor
        });
        return (created, true);
    }

    private async Task<(SupplierDto Dto, bool Created)> GetOrCreateSupplierAsync(ProductCreationRequest r, string actor)
    {
        var name = r.SupplierName.Trim();
        var existing = await _lookup.FindSupplierByNameAsync(name);
        if (existing != null) return (existing, false);

        var created = await _suppliers.CreateAsync(new SupplierDto
        {
            SupplierName = name,
            ContactName = r.ContactName,
            ContactTitle = r.ContactTitle,
            Phone = r.Phone,
            Address = r.Address,
            City = r.City,
            Country = r.Country,
            ModifiedBy = actor
        });
        return (created, true);
    }

    private static void Validate(ProductCreationRequest r)
    {
        if (r == null) throw new ProductFactoryException("La solicitud de creación es nula.");
        if (string.IsNullOrWhiteSpace(r.ProductName)) throw new ProductFactoryException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(r.CategoryName)) throw new ProductFactoryException("El nombre de la categoría es obligatorio.");
        if (string.IsNullOrWhiteSpace(r.SupplierName)) throw new ProductFactoryException("El nombre del proveedor es obligatorio.");
        if (r.UnitPrice < 0) throw new ProductFactoryException("El precio unitario no puede ser negativo.");
        if (r.UnitsInStock < 0) throw new ProductFactoryException("Las unidades en stock no pueden ser negativas.");
        if (r.Rating is < 0 or > 9.99m) throw new ProductFactoryException("La calificación debe estar entre 0 y 9.99.");
        if (r.ProductName.Trim().Length > 255) throw new ProductFactoryException("El nombre del producto excede 255 caracteres.");
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max];
}
