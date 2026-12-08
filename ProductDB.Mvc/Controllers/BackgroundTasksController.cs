using ProductDB.Business;
using ProductDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
   
    [Authorize]
    public class BackgroundTasksController : Controller
    {
        private const string AllowedRoles = "Administrator,Manager";

        private readonly BackgroundTaskManager _taskManager;

        public BackgroundTasksController()
        {
            _taskManager = new BackgroundTaskManager();
        }

        public ActionResult Index()
        {
            return View(BuildModel(new BackgroundTaskCreateDto()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AllowedRoles)]
        public ActionResult Create([Bind(Prefix = "Form")] BackgroundTaskCreateDto form)
        {
            if (form == null)
            {
                form = new BackgroundTaskCreateDto();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Revise los datos del formulario";
                return View("Index", BuildModel(form));
            }

            try
            {
                int id = _taskManager.CreateTask(form, User.Identity.Name);
                TempData["Mensaje"] = "Tarea #" + id + " creada, se procesara automaticamente en unos segundos";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No se pudo crear la tarea, intente de nuevo");
                return View("Index", BuildModel(form));
            }
        }

       
        [HttpGet]
        public ActionResult List()
        {
            try
            {
                var tasks = _taskManager.GetAllTasks().Select(t => new
                {
                    id = t.Id,
                    name = t.Name,
                    productName = t.ProductName,
                    status = t.Status,
                    createdBy = t.CreatedByName,
                    createdAt = t.CreatedAt.HasValue ? t.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm:ss") : "",
                    processedAt = t.ProcessedAt.HasValue ? t.ProcessedAt.Value.ToString("dd/MM/yyyy HH:mm:ss") : "",
                    errorMessage = t.ErrorMessage,
                    productId = t.ResultProductId
                }).ToList();

                return Json(new { ok = true, tasks = tasks }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                Response.StatusCode = 500;
                return Json(new { ok = false, message = "No se pudo actualizar la lista de tareas" }, JsonRequestBehavior.AllowGet);
            }
        }

        private bool CanCreate()
        {
            return User.IsInRole("Administrator") || User.IsInRole("Manager");
        }

        private BackgroundTaskIndexDto BuildModel(BackgroundTaskCreateDto form)
        {
            var model = new BackgroundTaskIndexDto
            {
                Form = form,
                CanCreate = CanCreate()
            };

            try
            {
                model.Tasks = _taskManager.GetAllTasks().ToList();
            }
            catch (Exception ex)
            {
                model.Tasks = new List<BackgroundTaskDto>();
                var inner = ex;
                while (inner.InnerException != null) { inner = inner.InnerException; }
                ViewBag.LoadError = "No se pudo cargar la lista de tareas: " + inner.Message;
            }

            return model;
        }
    }
}