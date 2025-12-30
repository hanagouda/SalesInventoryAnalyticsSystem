using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.ViewModels;

namespace SalesInventory.Infrastructure.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<IEnumerable<TopProductData>> GetTopSellingProductsAsync(int count = 10);
        Task<IEnumerable<ProductAlertData>> GetProductAlertsAsync();
        Task<IEnumerable<MonthlySalesData>> GetMonthlySalesAsync(int months = 12);
    }
}
