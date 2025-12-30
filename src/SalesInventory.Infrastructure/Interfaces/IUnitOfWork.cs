using SalesInventory.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Infrastructure.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        ISaleRepository Sales { get; }
        IRepository<Customer> Customers { get; }
        IRepository<Supplier> Suppliers { get; }

        Task<int> SaveChangesAsync();
    }
}
