namespace CasoPractico2.Library.Dtos;

public class ProductCreationResult
{
    public int ProductId { get; set; }
    public int InventoryId { get; set; }
    public int CategoryId { get; set; }
    public int SupplierId { get; set; }
    public bool CategoryWasCreated { get; set; }
    public bool SupplierWasCreated { get; set; }
}
