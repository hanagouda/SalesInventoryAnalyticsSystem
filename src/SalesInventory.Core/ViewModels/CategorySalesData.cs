using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.ViewModels
{
    public class CategorySalesData
    {
        public string Category { get; set; }
        public decimal TotalSales { get; set; }
        public int ProductCount { get; set; }

    }
}
