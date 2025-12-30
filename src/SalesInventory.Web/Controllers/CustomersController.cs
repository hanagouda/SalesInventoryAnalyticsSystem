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
    public class CustomersController(ICustomerService customerService) : Controller
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var customers = await customerService.GetAllCustomers();
            return View(customers);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var customer = await customerService.GetCustomerById(id);
                return View(customer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Customers/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]  
        public async Task<IActionResult> Create(CustomerDto customerDto)  
        {

            if (!ModelState.IsValid)  
            {
                return View(customerDto);
            }

            await customerService.CreateCustomer(customerDto);
            TempData["SuccessMessage"] = "Customer created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customers/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await customerService.GetCustomerById(id);
            return View(customer);
        }

        // POST: /Customers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return View(customerDto);
            }

            await customerService.UpdateCustomer(customerDto, customerDto.CustomerId!.Value);

            TempData["SuccessMessage"] = "Customer updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        // GET: /Customers/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await customerService.GetCustomerById(id);
            return View(customer);
        }
        // POST: /Customers/Delete
        [HttpPost]
        [ValidateAntiForgeryToken, ActionName("Delete")] 
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await customerService.DeleteCustomer(id);
            TempData["SuccessMessage"] = "Customer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
