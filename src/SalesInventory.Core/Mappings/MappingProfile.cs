using AutoMapper;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            /* Products */
            // DTO → Entity
            CreateMap<ProductDto, Product>()
                .ForMember(d => d.ProductId, o => o.Ignore())
                .ForMember(d => d.Supplier, o => o.Ignore()); // EF handles this

            // Entity → DTO
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.Supplier.Name));

            /* Suppliers */
            CreateMap<SupplierDto, Supplier>()
                .ForMember(d => d.SupplierId, o => o.Ignore());

            CreateMap<Supplier, SupplierDto>();

            /* Customers */
            CreateMap<CustomerDto, Customer>()
                .ForMember(d => d.CustomerId, o => o.Ignore());

            CreateMap<Customer, CustomerDto>();

            /* Sales */
            CreateMap<SaleDto, Sale>()
                .ForMember(d => d.SaleId, o => o.Ignore())
                .ForMember(d => d.Customer, o => o.Ignore());
               // .ForMember(d => d.SaleDetails, o => o.Ignore());

            CreateMap<Sale, SaleDto>()
                .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.Name));

            /* SaleDetails */
            CreateMap<SaleDetailDto, SaleDetail>()
                .ForMember(d => d.SaleDetailId, o => o.Ignore())
                .ForMember(d => d.Sale, o => o.Ignore())
                .ForMember(d => d.Product, o => o.Ignore());

            CreateMap<SaleDetail, SaleDetailDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name));
        }
    }
}
