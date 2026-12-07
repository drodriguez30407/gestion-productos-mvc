using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business

{
    public class CategoriesManager
    {
        private readonly CategoriesRepository _repository;

        public CategoriesManager()
        {
            _repository = new CategoriesRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Categories> GetAllCategoriesFromDataModel()
        {
            return _repository.GetAll();
        }

        public ProductDB.DataAcces.Categories GetCategoryFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Categories category)
        {
            _repository.Add(category);
        }

        public void Update(ProductDB.DataAcces.Categories category)
        {
            _repository.Update(category);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}