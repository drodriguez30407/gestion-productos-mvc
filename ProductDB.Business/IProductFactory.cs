using ProductDB.Models;

namespace ProductDB.Business
{
   
    public interface IProductFactory
    {
        ProductCreationResultDto CreateProduct(ProductCreationRequestDto request, string executedBy);
    }
}