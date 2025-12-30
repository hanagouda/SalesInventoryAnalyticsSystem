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
    public interface ISaleService
    {
        Task<IEnumerable<SaleDto>> GetAllSales();
        Task<SaleDto> GetSaleById(int id);
        Task<string> CreateSale(SaleDto saleDto);
        Task<string> UpdateSale(SaleDto saleDto, int id);
        Task<string> DeleteSale(int id);
    }
}
