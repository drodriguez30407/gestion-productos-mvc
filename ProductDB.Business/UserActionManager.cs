using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class UserActionsManager
    {
        private readonly UserActionsRepository _repository;

        public UserActionsManager()
        {
            _repository = new UserActionsRepository();
        }

        public IEnumerable<UserActions> GetAllUserActionsFromDataModel()
        {
            return _repository.GetAll();
        }

        public UserActions GetUserActionFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(UserActions userAction)
        {
            _repository.Add(userAction);
        }

        public void Update(UserActions userAction)
        {
            _repository.Update(userAction);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}