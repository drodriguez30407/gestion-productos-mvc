using ProductDB.DataAcces;
using ProductDB.Models;
using System;
using System.Linq;

namespace ProductDB.Business
{
  
    public class ProductFactory : IProductFactory
    {
        private const string DefaultActor = "BackgroundTask";

        public ProductCreationResultDto CreateProduct(
        ProductCreationRequestDto request, string executedBy)
        {
            return CreateProduct(request, executedBy, null);
        }

        public ProductCreationResultDto CreateProduct(
            ProductCreationRequestDto request,
            string executedBy,
            Action<ProductDBEntities, int> beforeCommit)
        {
            Validate(request);
            string actor = string.IsNullOrWhiteSpace(executedBy) ? DefaultActor : executedBy.Trim();
            DateTime now = DateTime.Now;

          
            using (var ctx = new ProductDBEntities())
            using (var tx = ctx.Database.BeginTransaction())
            {
                try
                {
                    
                    bool categoryCreated;
                    var category = GetOrCreateCategory(ctx, request, actor, now, out categoryCreated);

                    bool supplierCreated;
                    var supplier = GetOrCreateSupplier(ctx, request, actor, now, out supplierCreated);

                    ctx.SaveChanges(); 
                    var product = new Products
                    {
                        ProductName = request.ProductName.Trim(),
                        Description = request.ProductDescription,
                        Rating = request.Rating,
                        CategoryID = category.CategoryID,
                        SupplierID = supplier.SupplierID,
                        CreatedBy = Truncate(actor, 100),
                        ModifiedBy = actor,
                        LastModified = now
                    };
                    ctx.Set<Products>().Add(product);
                    ctx.SaveChanges(); 

                 
                    var inventory = new Inventory
                    {
                        UnitPrice = request.UnitPrice.Value,
                        UnitsInStock = request.UnitsInStock.Value,
                        ProductId = product.ProductID,
                        DateAdded = now,
                        LastUpdated = now,
                        ModifiedBy = actor
                    };
                    ctx.Set<Inventory>().Add(inventory);
                    ctx.SaveChanges();

                    
                    product.InventoryID = inventory.InventoryID;
                    ctx.SaveChanges();

                    beforeCommit?.Invoke(ctx, product.ProductID);
                    tx.Commit();

                    return new ProductCreationResultDto
                    {
                        ProductId = product.ProductID,
                        InventoryId = inventory.InventoryID,
                        CategoryId = category.CategoryID,
                        SupplierId = supplier.SupplierID
                    };
                }
                catch (ProductFactoryException)
                {
                    tx.Rollback();
                    throw;
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new ProductFactoryException(
                        "No se pudo crear el producto '" + request.ProductName + "': " + GetDeepestMessage(ex), ex);
                }
            }
        }

        private static Categories GetOrCreateCategory(ProductDBEntities ctx, ProductCreationRequestDto r, string actor, DateTime now, out bool created)
        {
            string name = r.CategoryName.Trim();

           
            var existing = ctx.Set<Categories>().FirstOrDefault(c => c.CategoryName == name);
            if (existing != null)
            {
                created = false;
                return existing;
            }

            var category = new Categories
            {
                CategoryName = name,
                Description = r.CategoryDescription,
                LastModified = now,
                ModifiedBy = actor
            };
            ctx.Set<Categories>().Add(category);
            created = true;
            return category;
        }

        private static Suppliers GetOrCreateSupplier(ProductDBEntities ctx, ProductCreationRequestDto r, string actor, DateTime now, out bool created)
        {
            string name = r.SupplierName.Trim();

            var existing = ctx.Set<Suppliers>().FirstOrDefault(s => s.SupplierName == name);
            if (existing != null)
            {
                created = false;
                return existing;
            }

            var supplier = new Suppliers
            {
                SupplierName = name,
                ContactName = r.SupplierContactName,
                ContactTitle = r.SupplierContactTitle,
                Phone = r.SupplierPhone,
                Address = r.SupplierAddress,
                City = r.SupplierCity,
                Country = r.SupplierCountry,
                LastModified = now,
                ModifiedBy = actor
            };
            ctx.Set<Suppliers>().Add(supplier);
            created = true;
            return supplier;
        }

        private static void Validate(ProductCreationRequestDto r)
        {
            if (r == null) throw new ProductFactoryException("La solicitud de creación es nula.");
            if (string.IsNullOrWhiteSpace(r.ProductName)) throw new ProductFactoryException("El nombre del producto es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.CategoryName)) throw new ProductFactoryException("El nombre de la categoría es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.SupplierName)) throw new ProductFactoryException("El nombre del proveedor es obligatorio.");
            if (!r.UnitPrice.HasValue) throw new ProductFactoryException("El precio unitario es obligatorio.");
            if (!r.UnitsInStock.HasValue) throw new ProductFactoryException("Las unidades en stock son obligatorias.");
            if (r.UnitPrice.Value < 0) throw new ProductFactoryException("El precio unitario no puede ser negativo.");
            if (r.UnitPrice.Value > 99999999.99m) throw new ProductFactoryException("El precio unitario excede el máximo permitido.");
            if (r.UnitsInStock.Value < 0) throw new ProductFactoryException("Las unidades en stock no pueden ser negativas.");
            if (r.Rating.HasValue && (r.Rating.Value < 0 || r.Rating.Value > 9.99m)) throw new ProductFactoryException("La calificación debe estar entre 0 y 9.99.");
            if (r.ProductName.Trim().Length > 255) throw new ProductFactoryException("El nombre del producto excede 255 caracteres.");
            if (r.CategoryName.Trim().Length > 255) throw new ProductFactoryException("El nombre de la categoría excede 255 caracteres.");
            if (r.SupplierName.Trim().Length > 255) throw new ProductFactoryException("El nombre del proveedor excede 255 caracteres.");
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
            return value.Length <= max ? value : value.Substring(0, max);
        }
    }
}