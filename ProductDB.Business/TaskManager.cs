using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class TaskManager
    {
        private readonly TaskRepository _repository;

        public TaskManager()
        {
            _repository = new TaskRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Tasks> GetAllTasksFromDataModel()
        {
            return _repository.GetAll();
        }

        public ProductDB.DataAcces.Tasks GetTaskFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Tasks task)
        {
            _repository.Add(task);
        }

        public void Update(ProductDB.DataAcces.Tasks task)
        {
            _repository.Update(task);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}