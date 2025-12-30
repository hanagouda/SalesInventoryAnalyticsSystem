using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.ViewModels
{
    public class DashboardViewModel
    {
        // Summary Cards.
        public decimal TotalRevenue { get; set; }
        public int TotalSales { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int LowStockProducts { get; set; }

        public decimal RevenueTrend { get; set; }  // Percentage.
        public int SalesTrend { get; set; }


        // Charts Data.
        public IEnumerable<MonthlySalesData> MonthlySales { get; set; }
        public IEnumerable<TopProductData> TopSellingProducts { get; set; }
        public List<CategorySalesData> SalesByCategory { get; set; } = new();
        public List<RecentSaleData> RecentSales { get; set; } = new();

        // Alerts.
        public IEnumerable<ProductAlertData> ProductAlerts { get; set; }
    }
}
