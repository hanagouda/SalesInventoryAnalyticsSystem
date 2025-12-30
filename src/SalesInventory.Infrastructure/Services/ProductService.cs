using AutoMapper;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using MimeKit.Encodings;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.Middleware;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.Services
{
    public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) :  IProductService
    {
        public async Task<IEnumerable<ProductDto>> GetAllProducts()
        {
            Log.Information("Fetching products");
            var products = await unitOfWork.Products.GetProductsWithSuppliersAsync();
            return mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetProductById(int id)
        {
            Log.Information("Fetching product with ID: {ProductId}", id);
            var product = await unitOfWork.Products.GetProductByIdWithSupplierAsync(id);
            if (product == null)
            {
                Log.Warning("Product not found. ProductId: {ProductId}", id);
                throw new NotFoundException("Product not found");
            }

            Log.Debug("Product found: {ProductName}", product.Name);
            return mapper.Map<ProductDto>(product);
        }

        public async Task<string> CreateProduct(ProductDto productDto)
        {
            Log.Information("Creating new product: {ProductName}", productDto.Name);
            if (productDto.SupplierId == null || productDto.SupplierId == 0)
                throw new BadRequestException("Supplier is required.");

            var product = mapper.Map<Product>(productDto);
            await unitOfWork.Products.AddAsync(product);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Product created successfully. ProductId: {ProductId}, Name: {ProductName}",
            product.ProductId, product.Name);
            return ("Product created successfully");
        }

        public async Task<string> UpdateProduct(ProductDto productDto, int id)
        {
            Log.Information("Updating product: {ProductName}", productDto.Name);
            var product = await unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                Log.Warning("Product not found. ProductId: {ProductId}", id);
                throw new NotFoundException("Product not found");
            }

            mapper.Map(productDto, product);
            await unitOfWork.Products.UpdateAsync(product);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Product updated successfully. ProductId: {ProductId}, Name: {ProductName}",
            product.ProductId, product.Name);
            return ("Product updated successfully");
        }

        public async Task<string> DeleteProduct(int id)
        {
            Log.Information("Deleting product: {ProductId}", id);
            var product = await unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                Log.Warning("Product not found. ProductId: {ProductId}", id);
                throw new NotFoundException("Product not found");
            }

            await unitOfWork.Products.DeleteAsync(product);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Product deleted successfully. ProductId: {ProductId}", id);
            return ("Product deleted successfully");
        }
    }
}
