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
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProducts();
        Task<ProductDto> GetProductById(int id);
        Task<string> CreateProduct(ProductDto productDto);
        Task<string> UpdateProduct(ProductDto productDto, int id);
        Task<string> DeleteProduct(int id);
    }
}
