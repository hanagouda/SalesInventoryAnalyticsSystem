using AutoMapper;
using Azure.Core;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.ViewModels;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Services
{
    public class DashboardService(Interfaces.IUnitOfWork unitOfWork) : IDashboardService
    {
        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var totalProducts = (await unitOfWork.Products.GetAllAsync()).Count();
            var totalRevenue = await unitOfWork.Sales.GetTotalRevenueAsync();
            var totalCustomers = (await unitOfWork.Customers.GetAllAsync()).Count();
            var totalSales = (await unitOfWork.Sales.GetAllAsync()).Count();
            var lowStockProducts = await unitOfWork.Products.CountLowStockAsync();


            return new DashboardViewModel
            {
                TotalProducts = totalProducts,
                TotalCustomers = totalCustomers,
                TotalRevenue = totalRevenue,
                TotalSales = totalSales,
                LowStockProducts = lowStockProducts,
                MonthlySales = await GetMonthlySalesAsync(12),
                TopSellingProducts = await GetTopSellingProductsAsync(5),
                ProductAlerts = await GetProductAlertsAsync(),
                RevenueTrend = 0,
                SalesTrend = 0
            };
        }

        public async Task<IEnumerable<MonthlySalesData>> GetMonthlySalesAsync(int months = 12)
        {
            var monthlySales = await unitOfWork.Sales.GetMonthlySalesAsync(months);
            return monthlySales
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month})
                .Select(g => new MonthlySalesData
            {
                Month = g.Key.Month,
                Year = g.Key.Year,
                Revenue = g.Sum(s => s.TotalAmount)
            })
                .OrderBy(x => x.Year)
                .ThenBy(x =>  x.Month)
                .ToList();
        }

        public async Task<IEnumerable<ProductAlertData>> GetProductAlertsAsync()
        {
            var products = await unitOfWork.Products.GetLowStockProductsAsync();
            return products
                .Select(p => new ProductAlertData
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                CurrentStock = p.QuantityInStock,
                ReorderLevel = p.ReorderLevel,
                AlertType = p.QuantityInStock == 0 ? "Out of Stock" : "Low Stock"
            })
                .ToList();
        }

        public async Task<IEnumerable<TopProductData>> GetTopSellingProductsAsync(int count = 10)
        {
            var details = await unitOfWork.Sales.GetAllSaleDetailsAsync();

            return details
                .GroupBy(sd => new {sd.ProductId, sd.Product.Name})
                .Select(g => new TopProductData
                {
                    ProductName = g.Key.Name,
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(10)
                .ToList();
        }
    }
}
