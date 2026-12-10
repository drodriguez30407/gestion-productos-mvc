using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class ComponentsController : Controller
    {
        private readonly ComponentsManager _componentManager;

        public ComponentsController()
        {
            _componentManager = new ComponentsManager();
        }

        public ActionResult Index()
        {
            var components = _componentManager.GetAllComponentsFromDataModel();
            return View(components);
        }

        public ActionResult Details(int id)
        {
            var component = _componentManager.GetComponentFromID(id);
            if (component == null)
            {
                return HttpNotFound();
            }

            return View(component);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Components component)
        {
            if (ModelState.IsValid)
            {

                _componentManager.Add(component);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            return View(component);
        }

        public ActionResult Edit(int id)
        {
            var component = _componentManager.GetComponentFromID(id);
            if (component == null)
            {
                return HttpNotFound();
            }

            return View(component);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Components component)
        {
            if (ModelState.IsValid)
            {

                var componentInfoBase = _componentManager.GetComponentFromID(component.ID);
                if (componentInfoBase == null)
                {
                    return HttpNotFound();
                }

                componentInfoBase.name = component.name;
                componentInfoBase.content = component.content;

                _componentManager.Update(componentInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View(component);
        }

        public ActionResult Delete(int id)
        {
            var component = _componentManager.GetComponentFromID(id);
            if (component == null)
            {
                return HttpNotFound();
            }

            return View(component);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _componentManager.Delete(id);
                TempData["Mensaje"] = "Registro eliminado exitosamente";
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el registro porque está siendo utilizado por otros registros.";
            }
            return RedirectToAction("Index");
        }
    }
}