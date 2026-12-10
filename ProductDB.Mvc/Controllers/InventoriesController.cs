using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class InventoriesController : Controller
    {
        private readonly InventoryManager _inventoryManager;
        private readonly ProductsManager _productsManager;

        public InventoriesController()
        {
            _inventoryManager = new InventoryManager();
            _productsManager = new ProductsManager();
        }

        public ActionResult Index()
        {
            CargarNombres();
            var inventories = _inventoryManager.GetAllInventoriesFromDataModel();
            return View(inventories);
        }

        public ActionResult Details(int id)
        {
            CargarNombres();
            var inventory = _inventoryManager.GetInventoryFromID(id);
            if (inventory == null)
            {
                return HttpNotFound();
            }

            return View(inventory);
        }

        public ActionResult Create()
        {
            CargarListas();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Inventory inventory)
        {
            if (ModelState.IsValid)
            {

                inventory.DateAdded = DateTime.Now;
                inventory.LastUpdated = DateTime.Now;
                inventory.ModifiedBy = UsuarioActual();

                _inventoryManager.Add(inventory);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(inventory);
            return View(inventory);
        }

        public ActionResult Edit(int id)
        {
            var inventory = _inventoryManager.GetInventoryFromID(id);
            if (inventory == null)
            {
                return HttpNotFound();
            }

            CargarListas(inventory);
            return View(inventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Inventory inventory)
        {
            if (ModelState.IsValid)
            {

                var inventoryInfoBase = _inventoryManager.GetInventoryFromID(inventory.InventoryID);
                if (inventoryInfoBase == null)
                {
                    return HttpNotFound();
                }

                inventoryInfoBase.UnitPrice = inventory.UnitPrice;
                inventoryInfoBase.UnitsInStock = inventory.UnitsInStock;
                inventoryInfoBase.ProductId = inventory.ProductId;
                inventoryInfoBase.LastUpdated = DateTime.Now;
                inventoryInfoBase.ModifiedBy = UsuarioActual();

                _inventoryManager.Update(inventoryInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(inventory);
            return View(inventory);
        }

        public ActionResult Delete(int id)
        {
            CargarNombres();
            var inventory = _inventoryManager.GetInventoryFromID(id);
            if (inventory == null)
            {
                return HttpNotFound();
            }

            return View(inventory);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _inventoryManager.Delete(id);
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
            ViewBag.Products = _productsManager.GetAllProductsFromDataModel().ToDictionary(p => p.ProductID, p => p.ProductName);
        }

        private void CargarListas(Inventory inventory = null)
        {
            ViewBag.ProductId = new SelectList(_productsManager.GetAllProductsFromDataModel().Select(p => new { p.ProductID, Texto = p.ProductName }), "ProductID", "Texto", inventory?.ProductId);
        }

        private string UsuarioActual()
        {
            return string.IsNullOrEmpty(User.Identity.Name) ? "Sistema" : User.Identity.Name;
        }
    }
}