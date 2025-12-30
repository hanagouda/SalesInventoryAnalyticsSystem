using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesInventory.Core.DTOs;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;

namespace SalesInventory.Infrastructure.Services
{
    public class BackgroundJobService(ApplicationDbContext dbContext, IEmailService emailService, ILogger<BackgroundJobService> logger, EmailSettingsDto emailSettingsDto)
    {
        [AutomaticRetry(Attempts = 3)]  // It tells Hangfire: if the job fails, automatically retry it up to 3 times before marking it as failed.
        public async Task CheckLowStockProducts()
        {
            var lowStockProducts = await dbContext.Products
                .Where(p => p.QuantityInStock <= p.ReorderLevel)
                .ToListAsync();

            foreach (var product in lowStockProducts)
            {
                await emailService.SendInventoryAlertAsync(
                    product.Name,
                    product.QuantityInStock,
                    product.ReorderLevel ?? 0);
            };

            logger.LogInformation("Checked {Count} low stock products", lowStockProducts.Count);
        }

        [AutomaticRetry(Attempts = 2)]
        public async Task GenerateDailySalesReport()
        {
            var today = DateTime.Today;
            var sales = await dbContext.Sales
                .Where(s => s.SaleDate.Date == today)
                .Include(s => s.SaleDetails).ThenInclude(sd => sd.Product)
                .ToListAsync();

            var totalSales = sales.Sum(s => s.TotalAmount);
            var totalItems = sales.SelectMany(s => s.SaleDetails).Sum(sd => sd.Quantity);

            var reportHtml = $@"
            <h2>Daily Sales Report - {today:yyyy-MM-dd}</h2>
            <p><strong>Total Sales:</strong> ${totalSales:F2}</p>
            <p><strong>Total Items Sold:</strong> {totalItems}</p>
            <p><strong>Number of Transactions:</strong> {sales.Count}</p>
        ";

            var email = new EmailDto
            {
                To = emailSettingsDto.ManagerEmail,
                Subject = $"Daily Sales Report - {today:yyyy-MM-dd}",
                Body = reportHtml
            };

            await emailService.SendEmailAsync(email);
            logger.LogInformation("Daily sales report generated for {Date}", today);
        }

    }
}
