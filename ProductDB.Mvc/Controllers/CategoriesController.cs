using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly CategoriesManager _categoryManager;

        public CategoriesController()
        {
            _categoryManager = new CategoriesManager();
        }

        public ActionResult Index()
        {
            var categories = _categoryManager.GetAllCategoriesFromDataModel();
            return View(categories);
        }

        public ActionResult Details(int id)
        {
            var category = _categoryManager.GetCategoryFromID(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Categories category)
        {
            if (ModelState.IsValid)
            {

                category.LastModified = DateTime.Now;
                category.ModifiedBy = UsuarioActual();

                _categoryManager.Add(category);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            return View(category);
        }

        public ActionResult Edit(int id)
        {
            var category = _categoryManager.GetCategoryFromID(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Categories category)
        {
            if (ModelState.IsValid)
            {

                var categoryInfoBase = _categoryManager.GetCategoryFromID(category.CategoryID);
                if (categoryInfoBase == null)
                {
                    return HttpNotFound();
                }

                categoryInfoBase.CategoryName = category.CategoryName;
                categoryInfoBase.Description = category.Description;
                categoryInfoBase.LastModified = DateTime.Now;
                categoryInfoBase.ModifiedBy = UsuarioActual();

                _categoryManager.Update(categoryInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View(category);
        }

        public ActionResult Delete(int id)
        {
            var category = _categoryManager.GetCategoryFromID(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _categoryManager.Delete(id);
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