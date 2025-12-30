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
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsWithSuppliersAsync();
        Task<Product?> GetProductByIdWithSupplierAsync(int id);
        Task<IEnumerable<Product>> GetLowStockProductsAsync();
        Task<int> CountLowStockAsync();
    }
}
