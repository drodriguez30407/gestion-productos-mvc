using ProductDB.DataAcces;
using ProductDB.Repositories;
using System.Collections;
using System.Collections.Generic;

namespace ProductDB.Business
{
    public class NotificationsManager
    {
        private readonly NotificationsRepository _repository;

        public NotificationsManager()
        {
            _repository = new NotificationsRepository();
        }

        public IEnumerable<ProductDB.DataAcces.Notifications> GetAllNotificationsFromDataModel()
        {
            return _repository.GetAll();
        }

    public ProductDB.DataAcces.Notifications GetNotificationFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(ProductDB.DataAcces.Notifications notification)
        {
            _repository.Add(notification);
        }

        public void Update(ProductDB.DataAcces.Notifications notification)
        {
            _repository.Update(notification);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}