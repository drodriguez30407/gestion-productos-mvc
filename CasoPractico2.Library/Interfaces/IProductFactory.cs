using CasoPractico2.Library.Dtos;

namespace CasoPractico2.Library.Interfaces;

public interface IProductFactory
{
    /// <summary>
    /// Crea (o asocia) Category y Supplier, crea Product e Inventory y los enlaza,
    /// todo en una sola transacción. Si algo falla no queda nada guardado.
    /// </summary>
    /// <exception cref="Exceptions.ProductFactoryException">Datos inválidos o fallo al guardar.</exception>
    Task<ProductCreationResult> CreateAsync(ProductCreationRequest request, CancellationToken ct = default);
}
