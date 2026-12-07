using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class UsersManager
    {
        private readonly UsersRepository _repository;

        public UsersManager()
        {
            _repository = new UsersRepository();
        }

        public IEnumerable<Users> GetAllUsersFromDataModel()
        {
            return _repository.GetAll();
        }

        public Users GetUserFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Users user)
        {
            _repository.Add(user);
        }

        public void Update(Users user)
        {
            _repository.Update(user);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}