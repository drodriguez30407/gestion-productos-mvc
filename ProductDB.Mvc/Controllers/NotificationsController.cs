using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly NotificationsManager _notificationManager;
        private readonly UsersManager _usersManager;

        public NotificationsController()
        {
            _notificationManager = new NotificationsManager();
            _usersManager = new UsersManager();
        }

        public ActionResult Index()
        {
            CargarNombres();
            var notifications = _notificationManager.GetAllNotificationsFromDataModel();
            return View(notifications);
        }

        public ActionResult Details(int id)
        {
            CargarNombres();
            var notification = _notificationManager.GetNotificationFromID(id);
            if (notification == null)
            {
                return HttpNotFound();
            }

            return View(notification);
        }

        public ActionResult Create()
        {
            CargarListas();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Notifications notification)
        {
            if (ModelState.IsValid)
            {

                notification.created_at = DateTime.Now;
                if (notification.is_read == null)
                {
                    notification.is_read = false;
                }

                _notificationManager.Add(notification);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(notification);
            return View(notification);
        }

        public ActionResult Edit(int id)
        {
            var notification = _notificationManager.GetNotificationFromID(id);
            if (notification == null)
            {
                return HttpNotFound();
            }

            CargarListas(notification);
            return View(notification);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Notifications notification)
        {
            if (ModelState.IsValid)
            {

                var notificationInfoBase = _notificationManager.GetNotificationFromID(notification.id);
                if (notificationInfoBase == null)
                {
                    return HttpNotFound();
                }

                notificationInfoBase.user_id = notification.user_id;
                notificationInfoBase.message = notification.message;
                notificationInfoBase.is_read = notification.is_read;

                _notificationManager.Update(notificationInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(notification);
            return View(notification);
        }

        public ActionResult Delete(int id)
        {
            CargarNombres();
            var notification = _notificationManager.GetNotificationFromID(id);
            if (notification == null)
            {
                return HttpNotFound();
            }

            return View(notification);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _notificationManager.Delete(id);
                TempData["Mensaje"] = "Registro eliminado exitosamente";
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el registro porque está siendo utilizado por otros registros.";
            }
            return RedirectToAction("Index");
        }

        private void CargarNombres()
        {
            ViewBag.Users = _usersManager.GetAllUsersFromDataModel().ToDictionary(u => u.UserID, u => u.Username);
        }

        private void CargarListas(Notifications notification = null)
        {
            ViewBag.user_id = new SelectList(_usersManager.GetAllUsersFromDataModel().Select(u => new { u.UserID, Texto = u.Username }), "UserID", "Texto", notification?.user_id);
        }
    }
}