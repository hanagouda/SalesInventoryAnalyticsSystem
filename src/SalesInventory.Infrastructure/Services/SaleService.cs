using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Core.Middleware;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using SalesInventory.Infrastructure.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.Services
{
    public class SaleService(IUnitOfWork unitOfWork, IMapper mapper) : ISaleService
    {
        public async Task<IEnumerable<SaleDto>> GetAllSales()
        {
            Log.Information("Fetching sales");
            var sales = await unitOfWork.Sales.GetSalesWithCustomersAsync();
            return mapper.Map<IEnumerable<SaleDto>>(sales);
        }

        public async Task<SaleDto> GetSaleById(int id)
        {
            Log.Information("Fetching sale with ID: {SaleId}", id);
            var sale = await unitOfWork.Sales.GetSaleByIdWithCustomerAsync(id);

            if (sale == null)
            {
                Log.Warning("Sale not found. SaleId: {SaleId}", id);
                throw new NotFoundException("Sale not found");
            }

            Log.Debug("Sale found: {SaleId}", sale.SaleId);
            return mapper.Map<SaleDto>(sale);
        }

        public async Task<string> CreateSale(SaleDto saleDto)
        {
            Log.Information("Creating new sale: {SaleId}", saleDto.SaleId);
            var sale = mapper.Map<Sale>(saleDto);

            sale.SaleDetails = saleDto.SaleDetails  // Convert all the sale detail DTOs into actual entity objects and attach them to the sale before saving.
                .Select(d => mapper.Map<SaleDetail>(d))
                .ToList();

            sale.TotalAmount = saleDto.SaleDetails.Sum(d => d.TotalPrice);
            await unitOfWork.Sales.AddAsync(sale);

            foreach (var detail in sale.SaleDetails)
            {
                var product = await unitOfWork.Products.GetByIdAsync(detail.ProductId);
                if (product == null) throw new NotFoundException("Product not found");

                product.QuantityInStock -= detail.Quantity;

                if (product.QuantityInStock < 0)
                    throw new BadRequestException($"Not enough stock for product {product.Name}");

                await unitOfWork.Products.UpdateAsync(product);
            }

            await unitOfWork.SaveChangesAsync();

            Log.Information("Sale created successfully. SaleId: {SaleId}",
            saleDto.SaleId);
            return ("Sale created successfully");
        }

        public async Task<string> UpdateSale(SaleDto saleDto, int id)
        {
            Log.Information("Updating sale: {SaleId}", saleDto.SaleId);
            var sale = await unitOfWork.Sales.GetByIdAsync(id);
            if (sale == null)
            {
                Log.Warning("Sale not found. SaleId: {SaleId}", id);
                throw new NotFoundException("Sale not found");
            }

            mapper.Map(saleDto, sale);
            sale.SaleDetails.Clear();

            sale.SaleDetails = saleDto.SaleDetails
           .Select(d => mapper.Map<SaleDetail>(d))
           .ToList();

            sale.TotalAmount = saleDto.SaleDetails.Sum(d => d.TotalPrice);

            await unitOfWork.Sales.UpdateAsync(sale);

            foreach (var detail in sale.SaleDetails)
            {
                var product = await unitOfWork.Products.GetByIdAsync(detail.ProductId);
                product.QuantityInStock -= detail.Quantity;

                if (product.QuantityInStock < 0)
                    throw new BadRequestException($"Not enough stock for product {product.Name}");

                await unitOfWork.Products.UpdateAsync(product);
            }

            await unitOfWork.SaveChangesAsync();

            Log.Information("Sale updated successfully. SaleId: {SaleId}",
            saleDto.SaleId);
            return ("Sale updated successfully");
        }

        public async Task<string> DeleteSale(int id)
        {
            Log.Information("Deleting sale: {SaleId}", id);
            var sale = await unitOfWork.Sales.GetByIdAsync(id);
            if (sale == null)
            {
                Log.Warning("Sale not found. SaleId: {SaleId}", id);
                throw new NotFoundException("Sale not found");
            }

            await unitOfWork.Sales.DeleteAsync(sale);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Sale deleted successfully. SaleId: {SaleId}",
            id);
            return ("Sale deleted successfully");
        }
    }
}
