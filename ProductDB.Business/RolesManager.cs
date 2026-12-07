using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class RolesManager
    {
        private readonly RolesRepository _repository;

        public RolesManager()
        {
            _repository = new RolesRepository();
        }

        public IEnumerable<Roles> GetAllRolesFromDataModel()
        {
            return _repository.GetAll();
        }

        public Roles GetRoleFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Roles role)
        {
            _repository.Add(role);
        }

        public void Update(Roles role)
        {
            _repository.Update(role);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}