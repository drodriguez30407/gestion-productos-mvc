using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class TasksController : Controller
    {
        private readonly TaskManager _taskManager;

        public TasksController()
        {
            _taskManager = new TaskManager();
        }

        public ActionResult Index()
        {
            var tasks = _taskManager.GetAllTasksFromDataModel();
            return View(tasks);
        }

        public ActionResult Details(int id)
        {
            var task = _taskManager.GetTaskFromID(id);
            if (task == null)
            {
                return HttpNotFound();
            }

            return View(task);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductDB.DataAcces.Tasks task)
        {
            if (ModelState.IsValid)
            {

                task.CreatedAt = DateTime.Now;
                task.LastModified = DateTime.Now;
                task.ModifiedBy = UsuarioActual();

                _taskManager.Add(task);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            return View(task);
        }

        public ActionResult Edit(int id)
        {
            var task = _taskManager.GetTaskFromID(id);
            if (task == null)
            {
                return HttpNotFound();
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductDB.DataAcces.Tasks task)
        {
            if (ModelState.IsValid)
            {

                var taskInfoBase = _taskManager.GetTaskFromID(task.Id);
                if (taskInfoBase == null)
                {
                    return HttpNotFound();
                }

                taskInfoBase.Name = task.Name;
                taskInfoBase.Description = task.Description;
                taskInfoBase.Status = task.Status;
                taskInfoBase.DueDate = task.DueDate;
                taskInfoBase.LastModified = DateTime.Now;
                taskInfoBase.ModifiedBy = UsuarioActual();

                _taskManager.Update(taskInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View(task);
        }

        public ActionResult Delete(int id)
        {
            var task = _taskManager.GetTaskFromID(id);
            if (task == null)
            {
                return HttpNotFound();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _taskManager.Delete(id);
                TempData["Mensaje"] = "Registro eliminado exitosamente";
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el registro porque está siendo utilizado por otros registros.";
            }
            return RedirectToAction("Index");
        }

        private string UsuarioActual()
        {
            return string.IsNullOrEmpty(User.Identity.Name) ? "Sistema" : User.Identity.Name;
        }
    }
}