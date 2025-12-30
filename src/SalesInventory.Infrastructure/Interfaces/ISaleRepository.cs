using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Interfaces
{
    public interface ISaleRepository : IRepository<Sale>
    {
        Task<IEnumerable<Sale>> GetSalesWithCustomersAsync();
        Task<Sale?> GetSaleByIdWithCustomerAsync(int id);
        Task<decimal> GetTotalRevenueAsync();
        Task<IEnumerable<SaleDetail>> GetAllSaleDetailsAsync();
        Task<IEnumerable<Sale>> GetMonthlySalesAsync(int month = 12);
        Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
