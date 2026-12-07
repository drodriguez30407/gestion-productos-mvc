using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class SuppliersManager
    {
        private readonly SuppliersRepository _repository;

        public SuppliersManager()
        {
            _repository = new SuppliersRepository();
        }

        public IEnumerable<Suppliers> GetAllSuppliersFromDataModel()
        {
            return _repository.GetAll();
        }

        public Suppliers GetSupplierFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Suppliers supplier)
        {
            _repository.Add(supplier);
        }

        public void Update(Suppliers supplier)
        {
            _repository.Update(supplier);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}