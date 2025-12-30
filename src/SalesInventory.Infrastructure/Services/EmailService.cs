using AutoMapper;
using Azure.Core;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit;
using SalesInventory.Core.DTOs;
using SalesInventory.Core.Entities;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using SalesInventory.Infrastructure.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SalesInventory.Core.Services
{
    public class EmailService(EmailSettingsDto emailSettingsDto) : IEmailService
    {
        public async Task SendEmailAsync(EmailDto emailDto)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(emailSettingsDto.FromName, emailSettingsDto.FromEmail));
                message.To.Add(new MailboxAddress("", emailDto.To));
                message.Subject = emailDto.Subject;

                var bodyBuilder = new BodyBuilder();  // Creates a helper object to build the email body (HTML or plain text).

                if (emailDto.IsHtml)
                    bodyBuilder.HtmlBody = emailDto.Body;
                else bodyBuilder.TextBody = emailDto.Body;

                message.Body = bodyBuilder.ToMessageBody();  // Converts the body builder to an actual message body and attaches it.

                using var client = new SmtpClient();
                client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
                await client.ConnectAsync(emailSettingsDto.SmtpServer, emailSettingsDto.SmtpPort, MailKit.Security.SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(emailSettingsDto.Username, emailSettingsDto.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                Log.Information("Email sent succesfully to {To}", emailDto.To);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to send email to {To}", emailDto.To);
                throw;
            }
        }

        public async Task SendInventoryAlertAsync(string productName, int currentStock, int reorderLevel)
        {
            var email = new EmailDto
            {
                To = emailSettingsDto.ManagerEmail,
                Subject = $"Low Stock Alert: {productName}",
                Body = $@"<h2> Inventory Alert </h2>
                <p><strong> Product:</strong> {productName}</p>
                <p><strong> Current Stock:</strong> {currentStock}</p>
                <p><strong> Reorder Level:</strong> {reorderLevel}</p>
                <p> Please reorder this product as soon as possible.</p>",
                IsHtml = true
            };

            await SendEmailAsync(email);
        }
    }
}
