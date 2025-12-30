using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Services;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace SalesInventory.Web.Controllers
{
    [Authorize]
    public class ProductsController(ApplicationDbContext dbContext, IProductService productService) : Controller
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var products = await productService.GetAllProducts();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var product = await productService.GetProductById(id);
                return View(product);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Products/Create
        public async Task<IActionResult> Create()  // The GET actions show the form or confirmation page.
        {
            ViewBag.Suppliers = new SelectList(await dbContext.Suppliers.ToListAsync(), "SupplierId", "Name");
            return View();
        }
        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]  // Protects against CSRF attacks (hackers from tricking logged-in users into submitting unwanted requests) by verifying a hidden security token.
        public async Task<IActionResult> Create(ProductDto productDto)  // The POST actions actually perform the operation (save, update, or delete).
        {

            if (!ModelState.IsValid)  // Checks if form input passes model validation (like [Required], [MaxLength]).
            {
                ViewBag.Suppliers = new SelectList(await dbContext.Suppliers.ToListAsync(), "SupplierId", "Name", productDto.SupplierId);
                return View(productDto);
            }

            await productService.CreateProduct(productDto);
            TempData["SuccessMessage"] = "Product created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var product = await productService.GetProductById(id);
            ViewBag.Suppliers = new SelectList(await dbContext.Suppliers.ToListAsync(), "SupplierId", "Name");
            return View(product);
        }

        // POST: /Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Suppliers = new SelectList(await dbContext.Suppliers.ToListAsync(), "SupplierId", "Name", productDto.SupplierId);
                return View(productDto);
            }

            await productService.UpdateProduct(productDto, productDto.ProductId!.Value);

            TempData["SuccessMessage"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        // GET: /Products/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var product = await productService.GetProductById(id);
            return View(product);
        }
        // POST: /Products/Delete
        [HttpPost]
        [ValidateAntiForgeryToken, ActionName("Delete")]  // [ActionName("Delete")] lets the POST method use the same action name Delete as the GET method, while allowing the method name in code to be different (to avoid naming conflicts).
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await productService.DeleteProduct(id);
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
