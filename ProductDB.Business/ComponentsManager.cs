using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class ComponentsManager
    {
        private readonly ComponentsRepository _repository;

        public ComponentsManager()
        {
            _repository = new ComponentsRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Components> GetAllComponentsFromDataModel()
        {
            return _repository.GetAll();
        }

        public ProductDB.DataAcces.Components GetComponentFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Components component)
        {
            _repository.Add(component);
        }

        public void Update(ProductDB.DataAcces.Components component)
        {
            _repository.Update(component);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}