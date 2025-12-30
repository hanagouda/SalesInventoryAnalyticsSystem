using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.Services;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace SalesInventory.Web.Controllers
{
    [Authorize]
    public class SuppliersController(ISupplierService supplierService) : Controller
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var suppliers = await supplierService.GetAllSuppliers();
            return View(suppliers);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var supplier = await supplierService.GetSupplierById(id);
                return View(supplier);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Suppliers/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Suppliers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierDto supplierDto)  
        {

            if (!ModelState.IsValid)
            {
                return View(supplierDto);
            }

            await supplierService.CreateSupplier(supplierDto);
            TempData["SuccessMessage"] = "Supplier created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Suppliers/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await supplierService.GetSupplierById(id);
            return View(supplier);
        }

        // POST: /Suppliers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SupplierDto supplierDto)
        {
            if (!ModelState.IsValid)
            {
                return View(supplierDto);
            }

            await supplierService.UpdateSupplier(supplierDto, supplierDto.SupplierId!.Value);

            TempData["SuccessMessage"] = "Supplier updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        // GET: /Suppliers/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await supplierService.GetSupplierById(id);
            return View(supplier);
        }
        // POST: /Suppliers/Delete
        [HttpPost]
        [ValidateAntiForgeryToken, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await supplierService.DeleteSupplier(id);
            TempData["SuccessMessage"] = "Supplier deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
