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
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllSuppliers();
        Task<SupplierDto> GetSupplierById(int id);
        Task<string> CreateSupplier(SupplierDto supplierDto);
        Task<string> UpdateSupplier(SupplierDto supplierDto, int id);
        Task<string> DeleteSupplier(int id);
    }
}
