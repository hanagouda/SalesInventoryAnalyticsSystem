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
    public class SalesController(ApplicationDbContext dbContext, ISaleService saleService) : Controller
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var sales = await saleService.GetAllSales();
            return View(sales);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var sale = await saleService.GetSaleById(id);
                return View(sale);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Sales/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = new SelectList(await dbContext.Customers.ToListAsync(), "CustomerId", "Name");
            ViewBag.Products = await dbContext.Products
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        Name = p.Name,
                        UnitPrice = p.UnitPrice
                    })
                    .ToListAsync();
            return View();
        }
        // POST: /Sales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleDto saleDto)
        {

            if (!ModelState.IsValid)
            {
                ViewBag.Customers = new SelectList(await dbContext.Customers.ToListAsync(), "CustomerId", "Name", saleDto.CustomerId);
                ViewBag.Products = await dbContext.Products
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        Name = p.Name,
                        UnitPrice = p.UnitPrice
                    })
                    .ToListAsync();
            }

            await saleService.CreateSale(saleDto);
            TempData["SuccessMessage"] = "Sale created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Sales/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var sale = await saleService.GetSaleById(id);
            ViewBag.Customers = new SelectList(await dbContext.Customers.ToListAsync(), "CustomerId", "Name");
            ViewBag.Products = await dbContext.Products
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        Name = p.Name,
                        UnitPrice = p.UnitPrice
                    })
                    .ToListAsync();
            return View(sale);
        }

        // POST: /Sales/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaleDto saleDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers = new SelectList(await dbContext.Customers.ToListAsync(), "CustomerId", "Name", saleDto.CustomerId);
                ViewBag.Products = await dbContext.Products
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        Name = p.Name,
                        UnitPrice = p.UnitPrice
                    })
                    .ToListAsync();

                return View(saleDto);
            }

            await saleService.UpdateSale(saleDto, saleDto.SaleId!.Value);

            TempData["SuccessMessage"] = "Sale updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        // GET: /Sales/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await saleService.GetSaleById(id);
            return View(sale);
        }
        // POST: /Sales/Delete
        [HttpPost]
        [ValidateAntiForgeryToken, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await saleService.DeleteSale(id);
            TempData["SuccessMessage"] = "Sale deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
