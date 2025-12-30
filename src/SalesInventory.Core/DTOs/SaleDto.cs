using SalesInventory.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.DTOs
{
    public class SaleDto
    {
        public int? SaleId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [Required]
        public string PaymentMethod { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public List<SaleDetailDto> SaleDetails { get; set; }
    }
}
