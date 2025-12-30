using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using SalesInventory.Core.Entities;
using SalesInventory.Core.ViewModels;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Repositories
{
    public class SaleRepository : Repository<Sale>, ISaleRepository
    {
        public SaleRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Sale>> GetMonthlySalesAsync(int months = 12)  
        {
            var now = DateTime.Now;
            var fromDate = now.AddMonths(-months);  // Get all sales from 1 year ago to now.

            return await dbSet
                .Where(s => s.SaleDate >= fromDate)
                .OrderBy(s => s.SaleDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleDetail>> GetAllSaleDetailsAsync()  
        {
            return await dbContext.SalesDetail
                .Include(sd => sd.Product)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()  
        {
            return await dbSet.SumAsync(s => s.TotalAmount);
        }

        public async Task<IEnumerable<Sale>> GetSalesWithCustomersAsync()
        {
            return await dbSet
                .Include(s => s.Customer)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Sale?> GetSaleByIdWithCustomerAsync(int id)
        {
            return await dbSet
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails).ThenInclude(sd => sd.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SaleId == id);
        }

        public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await dbSet
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .OrderByDescending(s => s.SaleDate)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
