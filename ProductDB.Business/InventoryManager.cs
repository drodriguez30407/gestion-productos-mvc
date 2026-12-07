using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class InventoryManager
    {
        private readonly InventoryRepository _repository;

        public InventoryManager()
        {
            _repository = new InventoryRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Inventory> GetAllInventoriesFromDataModel()
        {
            return _repository.GetAll();
        }

        public ProductDB.DataAcces.Inventory GetInventoryFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Inventory inventory)
        {
            _repository.Add(inventory);
        }

        public void Update(ProductDB.DataAcces.Inventory inventory)
        {
            _repository.Update(inventory);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}