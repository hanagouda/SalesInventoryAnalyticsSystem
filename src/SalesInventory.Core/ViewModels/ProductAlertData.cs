using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.ViewModels
{
    public class ProductAlertData
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int? ReorderLevel { get; set; }
        public string AlertType { get; set; } = string.Empty; // "Low Stock", "Out of Stock".
    }
}
