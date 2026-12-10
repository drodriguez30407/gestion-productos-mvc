using ProductDB.Models;
using System;
using ProductDB.DataAcces;


namespace ProductDB.Business
{
   
    public interface IProductFactory
    {
        ProductCreationResultDto CreateProduct(ProductCreationRequestDto request, string executedBy);
        ProductCreationResultDto CreateProduct(
        ProductCreationRequestDto request,
        string executedBy,
        Action<ProductDBEntities, int> beforeCommit);
    }
}