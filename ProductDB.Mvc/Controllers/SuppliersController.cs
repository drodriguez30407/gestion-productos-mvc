using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly SuppliersManager _supplierManager;

        public SuppliersController()
        {
            _supplierManager = new SuppliersManager();
        }

        public ActionResult Index()
        {
            var suppliers = _supplierManager.GetAllSuppliersFromDataModel();
            return View(suppliers);
        }

        public ActionResult Details(int id)
        {
            var supplier = _supplierManager.GetSupplierFromID(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }

            return View(supplier);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Suppliers supplier)
        {
            if (ModelState.IsValid)
            {

                supplier.LastModified = DateTime.Now;
                supplier.ModifiedBy = UsuarioActual();

                _supplierManager.Add(supplier);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            return View(supplier);
        }

        public ActionResult Edit(int id)
        {
            var supplier = _supplierManager.GetSupplierFromID(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }

            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Suppliers supplier)
        {
            if (ModelState.IsValid)
            {

                var supplierInfoBase = _supplierManager.GetSupplierFromID(supplier.SupplierID);
                if (supplierInfoBase == null)
                {
                    return HttpNotFound();
                }

                supplierInfoBase.SupplierName = supplier.SupplierName;
                supplierInfoBase.ContactName = supplier.ContactName;
                supplierInfoBase.ContactTitle = supplier.ContactTitle;
                supplierInfoBase.Phone = supplier.Phone;
                supplierInfoBase.Address = supplier.Address;
                supplierInfoBase.City = supplier.City;
                supplierInfoBase.Country = supplier.Country;
                supplierInfoBase.LastModified = DateTime.Now;
                supplierInfoBase.ModifiedBy = UsuarioActual();

                _supplierManager.Update(supplierInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View(supplier);
        }

        public ActionResult Delete(int id)
        {
            var supplier = _supplierManager.GetSupplierFromID(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }

            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _supplierManager.Delete(id);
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