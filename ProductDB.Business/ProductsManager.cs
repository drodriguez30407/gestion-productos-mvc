using System.Collections;
using System.Collections.Generic;
using ProductDB.Repositories;
using ProductDB.DataAcces;

namespace ProductDB.Business
{
    public class ProductsManager
    {
        private readonly ProductsRepository _repository;

        public ProductsManager()
        {
            _repository = new ProductsRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Products> GetAllProductsFromDataModel()
        {
            return _repository.GetAll();
        }

        public ProductDB.DataAcces.Products GetProductFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Products product)
        {
            _repository.Add(product);
        }

        public void Update(ProductDB.DataAcces.Products product)
        {
            _repository.Update(product);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}