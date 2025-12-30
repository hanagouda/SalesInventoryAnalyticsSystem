using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.Entities;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        {
            return await dbSet
                .Where(p => p.QuantityInStock <= p.ReorderLevel)
                .Include(p => p.Supplier)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> CountLowStockAsync()
        {
            return await dbSet.CountAsync(p => p.QuantityInStock <= p.ReorderLevel);
        }

        public async Task<Product?> GetProductByIdWithSupplierAsync(int id)
        {
            return await dbSet
                .Include(p => p.Supplier)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<IEnumerable<Product>> GetProductsWithSuppliersAsync()
        {
            return await dbSet
                .Include(p => p.Supplier)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
