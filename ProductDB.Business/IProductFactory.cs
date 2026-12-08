using ProductDB.Models;
using System;

namespace ProductDB.Business
{
    
    public interface IProductFactory
    {
        ProductCreationResultDto CreateProduct(ProductCreationRequestDto request, string executedBy);
    }


    public class PendingProductFactory : IProductFactory
    {
        public ProductCreationResultDto CreateProduct(ProductCreationRequestDto request, string executedBy)
        {
            throw new NotImplementedException("El factory de productos aun no esta implementado");
        }
    }
}