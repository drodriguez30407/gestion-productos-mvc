using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class UserRolesManager
    {
        private readonly UserRolesRepository _repository;

        public UserRolesManager()
        {
            _repository = new UserRolesRepository();
        }

        public IEnumerable<UserRoles> GetAllUserRolesFromDataModel()
        {
            return _repository.GetAll();
        }

        public UserRoles GetUserRoleFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(UserRoles userRole)
        {
            _repository.Add(userRole);
        }

        public void Update(UserRoles userRole)
        {
            _repository.Update(userRole);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}