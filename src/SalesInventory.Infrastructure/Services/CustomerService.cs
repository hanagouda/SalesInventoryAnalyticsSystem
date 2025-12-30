using AutoMapper;
using Azure.Core;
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
    public class CustomerService(IUnitOfWork unitOfWork, IMapper mapper) : ICustomerService
    {
        public async Task<IEnumerable<CustomerDto>> GetAllCustomers()
        {
            Log.Information("Fetching customers");
            var customers = await unitOfWork.Customers.GetAllAsync();
            return mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        public async Task<CustomerDto> GetCustomerById(int id)
        {
            Log.Information("Fetching customer with ID: {CustomerId}", id);
            var customer = await unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
            {
                Log.Warning("Customer not found. CustomerId: {CustomerId}", id);
                throw new NotFoundException("Customer not found");
            }

            Log.Debug("Customer found: {CustomerName}", customer.Name);
            return mapper.Map<CustomerDto>(customer);
        }

        public async Task<string> CreateCustomer(CustomerDto customerDto)
        {
            Log.Information("Creating new customer: {CustomerName}", customerDto.Name);
            var customer = mapper.Map<Customer>(customerDto);

            await unitOfWork.Customers.AddAsync(customer);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Customer created successfully. CustomerId: {CustomerId}, Name: {CustomerName}",
            customer.CustomerId, customer.Name);
            return ("Customer created successfully");
        }

        public async Task<string> UpdateCustomer(CustomerDto customerDto, int id)
        {
            Log.Information("Updating customer: {CustomerName}", customerDto.Name);
            var customer = await unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
            {
                Log.Warning("Customer not found. CustomerId: {CustomerId}", id);
                throw new NotFoundException("Customer not found");
            }

            mapper.Map(customerDto, customer);
            await unitOfWork.Customers.UpdateAsync(customer);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Customer created successfully. CustomerId: {CustomerId}, Name: {CustomerName}",
            customer.CustomerId, customer.Name);
            return ("Customer updated successfully");
        }

        public async Task<string> DeleteCustomer(int id)
        {
            Log.Information("Deleting customer: {CustomerId}", id);
            var customer = await unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
            {
                Log.Warning("Customer not found. CustomerId: {CustomerId}", id);
                throw new NotFoundException("Customer not found");
            }

            await unitOfWork.Customers.DeleteAsync(customer);
            await unitOfWork.SaveChangesAsync();

            Log.Information("Customer deleted successfully. CustomerId: {CustomerId}", id);
            return ("Customer deleted successfully");
        }
    }
}
