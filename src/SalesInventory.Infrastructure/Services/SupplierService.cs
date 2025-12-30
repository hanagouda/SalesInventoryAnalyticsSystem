using AutoMapper;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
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
    public class SupplierService(IUnitOfWork unitOfWork, IMapper mapper) : ISupplierService
    {
        public async Task<IEnumerable<SupplierDto>> GetAllSuppliers()
        {
            Log.Information("Fetching suppliers");
            var suppliers = await unitOfWork.Suppliers.GetAllAsync();
            return mapper.Map<IEnumerable<SupplierDto>>(suppliers);
        }

        public async Task<SupplierDto> GetSupplierById(int id)
        {
            Log.Information("Fetching supplier with ID: {SupplierId}", id);
            var supplier = await unitOfWork.Suppliers.GetByIdAsync(id);
            if (supplier == null)
            {
                Log.Warning("Supplier not found. SupplierId: {SupplierId}", id);
                throw new NotFoundException("Supplier not found");
            }

            Log.Debug("Supplier found: {SupplierName}", supplier.Name);
            return mapper.Map<SupplierDto>(supplier);
        }

        public async Task<string> CreateSupplier(SupplierDto supplierDto)
        {
            Log.Information("Creating new supplier: {SupplierName}", supplierDto.Name);
            var supplier = mapper.Map<Supplier>(supplierDto);

            await unitOfWork.Suppliers.AddAsync(supplier);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Supplier created successfully. SupplierId: {SupplierId}, Name: {SupplierName}",
            supplier.SupplierId, supplier.Name);
            return ("Supplier created successfully");
        }

        public async Task<string> UpdateSupplier(SupplierDto supplierDto, int id)
        {
            Log.Information("Updating supplier: {SupplierName}", supplierDto.Name);
            var supplier = await unitOfWork.Suppliers.GetByIdAsync(id);
            if (supplier == null)
            {
                Log.Warning("Supplier not found. SupplierId: {SupplierId}", id);
                throw new NotFoundException("Supplier not found");
            }

            mapper.Map(supplierDto, supplier);
            await unitOfWork.Suppliers.UpdateAsync(supplier);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Supplier created successfully. SupplierId: {SupplierId}, Name: {SupplierName}",
            supplier.SupplierId, supplier.Name);
            return ("Supplier updated successfully");
        }

        public async Task<string> DeleteSupplier(int id)
        {
            Log.Information("Deleting supplier: {SupplierId}", id);
            var supplier = await unitOfWork.Suppliers.GetByIdAsync(id);
            if (supplier == null)
            {
                Log.Warning("Supplier not found. SupplierId: {SupplierId}", id);
                throw new NotFoundException("Supplier not found");
            }

            await unitOfWork.Suppliers.DeleteAsync(supplier);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Supplier deleted successfully. SupplierId: {SupplierId}", id);
            return ("Supplier deleted successfully");
        }
    }
}
