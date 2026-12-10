using ProductDB.Business;
using ProductDB.DataAcces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductsManager _productManager;
        private readonly CategoriesManager _categoriesManager;
        private readonly SuppliersManager _suppliersManager;
        private readonly InventoryManager _inventoryManager;

        public ProductsController()
        {
            _productManager = new ProductsManager();
            _categoriesManager = new CategoriesManager();
            _suppliersManager = new SuppliersManager();
            _inventoryManager = new InventoryManager();
        }

        public ActionResult Index()
        {
            CargarNombres();
            var products = _productManager.GetAllProductsFromDataModel();
            return View(products);
        }

        public ActionResult Details(int id)
        {
            CargarNombres();
            var product = _productManager.GetProductFromID(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        public ActionResult Create()
        {
            CargarListas();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Products product)
        {
            if (ModelState.IsValid)
            {

                product.CreatedBy = UsuarioActual();
                product.LastModified = DateTime.Now;
                product.ModifiedBy = UsuarioActual();

                _productManager.Add(product);
                TempData["Mensaje"] = "Registro creado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(product);
            return View(product);
        }

        public ActionResult Edit(int id)
        {
            var product = _productManager.GetProductFromID(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            CargarListas(product);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Products product)
        {
            if (ModelState.IsValid)
            {

                var productInfoBase = _productManager.GetProductFromID(product.ProductID);
                if (productInfoBase == null)
                {
                    return HttpNotFound();
                }

                productInfoBase.ProductName = product.ProductName;
                productInfoBase.InventoryID = product.InventoryID;
                productInfoBase.SupplierID = product.SupplierID;
                productInfoBase.Description = product.Description;
                productInfoBase.Rating = product.Rating;
                productInfoBase.CategoryID = product.CategoryID;
                productInfoBase.LastModified = DateTime.Now;
                productInfoBase.ModifiedBy = UsuarioActual();

                _productManager.Update(productInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            CargarListas(product);
            return View(product);
        }

        public ActionResult Delete(int id)
        {
            CargarNombres();
            var product = _productManager.GetProductFromID(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _productManager.Delete(id);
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
            ViewBag.Categories = _categoriesManager.GetAllCategoriesFromDataModel().ToDictionary(c => c.CategoryID, c => c.CategoryName);
            ViewBag.Suppliers = _suppliersManager.GetAllSuppliersFromDataModel().ToDictionary(s => s.SupplierID, s => s.SupplierName);
            ViewBag.Inventories = _inventoryManager.GetAllInventoriesFromDataModel().ToDictionary(i => i.InventoryID, i => "Inventario #" + i.InventoryID + " (" + i.UnitsInStock + " uds)");
        }

        private void CargarListas(Products product = null)
        {
            ViewBag.CategoryID = new SelectList(_categoriesManager.GetAllCategoriesFromDataModel().Select(c => new { c.CategoryID, Texto = c.CategoryName }), "CategoryID", "Texto", product?.CategoryID);
            ViewBag.SupplierID = new SelectList(_suppliersManager.GetAllSuppliersFromDataModel().Select(s => new { s.SupplierID, Texto = s.SupplierName }), "SupplierID", "Texto", product?.SupplierID);
            ViewBag.InventoryID = new SelectList(_inventoryManager.GetAllInventoriesFromDataModel().Select(i => new { i.InventoryID, Texto = "Inventario #" + i.InventoryID + " (" + i.UnitsInStock + " uds)" }), "InventoryID", "Texto", product?.InventoryID);
        }

        private string UsuarioActual()
        {
            return string.IsNullOrEmpty(User.Identity.Name) ? "Sistema" : User.Identity.Name;
        }
    }
}