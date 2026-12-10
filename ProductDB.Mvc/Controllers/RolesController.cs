using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class RolesController : Controller
    {
        private readonly RolesManager _roleManager;

        public RolesController()
        {
            _roleManager = new RolesManager();
        }

        public ActionResult Index()
        {
            var roles = _roleManager.GetAllRolesFromDataModel();
            return View(roles);
        }

        public ActionResult Details(int id)
        {
            var role = _roleManager.GetRoleFromID(id);
            if (role == null)
            {
                return HttpNotFound();
            }

            return View(role);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Roles role)
        {
            if (ModelState.IsValid)
            {

                _roleManager.Add(role);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            return View(role);
        }

        public ActionResult Edit(int id)
        {
            var role = _roleManager.GetRoleFromID(id);
            if (role == null)
            {
                return HttpNotFound();
            }

            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Roles role)
        {
            if (ModelState.IsValid)
            {

                var roleInfoBase = _roleManager.GetRoleFromID(role.RoleID);
                if (roleInfoBase == null)
                {
                    return HttpNotFound();
                }

                roleInfoBase.RoleName = role.RoleName;

                _roleManager.Update(roleInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View(role);
        }

        public ActionResult Delete(int id)
        {
            var role = _roleManager.GetRoleFromID(id);
            if (role == null)
            {
                return HttpNotFound();
            }

            return View(role);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _roleManager.Delete(id);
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