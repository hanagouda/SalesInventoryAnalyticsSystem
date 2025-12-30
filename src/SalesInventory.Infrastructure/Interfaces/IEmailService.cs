using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SalesInventory.Core.DTOs;

namespace SalesInventory.Infrastructure.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailDto emailDto);
        Task SendInventoryAlertAsync(string productName, int currentStock, int reorderLevel);
    }
}
