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
    public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
    {
        public IProductRepository Products { get; } = new ProductRepository(dbContext);

        public ISaleRepository Sales { get; } = new SaleRepository(dbContext);

        public IRepository<Customer> Customers { get; } = new Repository<Customer>(dbContext);

        public IRepository<Supplier> Suppliers { get; } = new Repository<Supplier>(dbContext);

        public void Dispose() => dbContext.Dispose();  // Closes and cleans up the database connection.

        public async Task<int> SaveChangesAsync() => await dbContext.SaveChangesAsync();
    }
}
