# 🏢 Sales Inventory Analytics System

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-512BD4)](https://docs.microsoft.com/en-us/aspnet/core/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

> Enterprise-grade inventory management system built with Clean Architecture, featuring real-time analytics, automated background processing, and production-ready error handling.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Project Structure](#project-structure)
- [Features in Detail](#features-in-detail)
- [Security](#security)
- [API Documentation](#api-documentation)
- [Deployment](#deployment)
- [License](#license)
- [Author](#author)

---

## 🎯 Overview

A comprehensive **Sales Inventory Management System** designed to handle product inventory, sales tracking, customer management, and real-time analytics. Built with modern software engineering practices and enterprise-level architecture patterns.

**Perfect for:** Small to medium businesses needing automated inventory management with role-based access control, scheduled reporting, and real-time dashboards.

---

## ✨ Key Features

### 🛍️ Core Functionality
- **Product Management** - Full CRUD operations with supplier tracking
- **Sales Processing** - Multi-item sales with automatic stock deduction
- **Customer & Supplier Management** - Complete contact and relationship tracking
- **Real-time Dashboard** - Revenue analytics, sales trends, and inventory alerts
- **Low Stock Alerts** - Automated notifications when inventory falls below reorder levels

### 🔐 Security & Authentication
- **ASP.NET Core Identity** - Secure user authentication with password hashing
- **Role-Based Authorization** - Three-tier access control (Admin, Manager, Employee)
- **Protected Endpoints** - All sensitive operations require authentication
- **Anti-CSRF Protection** - Secure forms with anti-forgery tokens

### ⚙️ Background Processing
- **Hangfire Integration** - Reliable background job processing
- **Scheduled Jobs:**
  - Daily sales reports (6 PM)
  - Low stock alerts (9 AM)
- **Job Monitoring** - Web-based dashboard at `/hangfire`

### 📧 Email Notifications
- **Automated Reports** - Daily sales summaries sent to managers
- **Inventory Alerts** - Email notifications for low/out-of-stock items
- **HTML Templates** - Professional, branded email formatting

### 🚨 Error Handling & Logging
- **Custom Exception Hierarchy** - Structured error types (NotFound, BadRequest, etc.)
- **RFC 7807 Compliant** - Standardized API error responses
- **Global Exception Middleware** - Centralized error handling
- **Serilog Logging** - Structured logs with console and file outputs
- **Environment-Aware** - Detailed errors in development, safe messages in production

### 📊 Analytics & Reporting
- **Monthly Revenue Charts** - Visual trends with Chart.js
- **Top Products Analysis** - Best-selling items tracking
- **Stock Level Monitoring** - Real-time inventory status
- **Alert Management** - Critical stock warnings

---

## 🛠️ Tech Stack

### Backend
| Technology | Version | Purpose |
|------------|---------|---------|
| [.NET](https://dotnet.microsoft.com/) | 9.0 | Application framework |
| [ASP.NET Core MVC](https://docs.microsoft.com/en-us/aspnet/core/mvc/overview) | 9.0 | Web framework |
| [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) | 9.0 | ORM & data access |
| [SQL Server](https://www.microsoft.com/sql-server) | 2019+ | Database |
| [AutoMapper](https://automapper.org/) | 12.0 | Object mapping |
| [Hangfire](https://www.hangfire.io/) | 1.8 | Background jobs |
| [Serilog](https://serilog.net/) | 4.3 | Structured logging |
| [MailKit](https://github.com/jstedfast/MailKit) | 4.14 | Email service |

### Frontend
| Technology | Version | Purpose |
|------------|---------|---------|
| [Bootstrap](https://getbootstrap.com/) | 5.3 | UI framework |
| [Chart.js](https://www.chartjs.org/) | 4.x | Data visualization |
| [Razor Pages](https://docs.microsoft.com/en-us/aspnet/core/razor-pages/) | - | Server-side rendering |

### Development Tools
- **Visual Studio 2022** / VS Code / Rider
- **SQL Server Management Studio (SSMS)**
- **Git** for version control

---

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
┌─────────────────────────────────────────────┐
│           SalesInventory.Web                │
│     (Controllers, Views, Middleware)        │
└──────────────────┬──────────────────────────┘
                   │
┌──────────────────▼──────────────────────────┐
│      SalesInventory.Infrastructure          │
│   (Repositories, Services, Data Access)     │
└──────────────────┬──────────────────────────┘
                   │
┌──────────────────▼──────────────────────────┐
│         SalesInventory.Core                 │
│   (Entities, DTOs, Interfaces, Models)      │
└─────────────────────────────────────────────┘
```

### Design Patterns Implemented
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Unit of Work Pattern** - Transaction management
- ✅ **Dependency Injection** - Loose coupling
- ✅ **Middleware Pattern** - Request/response pipeline
- ✅ **Service Layer Pattern** - Business logic separation
- ✅ **DTO Pattern** - Data transfer objects

### SOLID Principles
- ✅ **Single Responsibility** - Each class has one job
- ✅ **Open/Closed** - Open for extension, closed for modification
- ✅ **Liskov Substitution** - Interface-based programming
- ✅ **Interface Segregation** - Specific, focused interfaces
- ✅ **Dependency Inversion** - Depend on abstractions

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server) (Express edition is fine)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) / [VS Code](https://code.visualstudio.com/) / [Rider](https://www.jetbrains.com/rider/)
- [Git](https://git-scm.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/SalesInventoryAnalyticsSystem.git
   cd SalesInventoryAnalyticsSystem
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string**
   
   Edit `src/SalesInventory.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "SalesInventoryConnection": "Server=YOUR_SERVER_NAME;Database=SalesInventory;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   
   > 💡 **Tip:** For SQL Server Express, use `Server=localhost\\SQLEXPRESS`

4. **Apply database migrations**
   ```bash
   cd src/SalesInventory.Web
   dotnet ef database update
   ```

5. **Configure email settings (Optional)**
   
   For email notifications to work, update in `appsettings.json`:
   ```json
   "EmailSettings": {
     "FromName": "Your Company",
     "FromEmail": "your-email@gmail.com",
     "Username": "your-email@gmail.com",
     "Password": "your-app-password",
     "SmtpServer": "smtp.gmail.com",
     "SmtpPort": 465,
     "ManagerEmail": "manager@example.com"
   }
   ```
   
   > 🔒 **Note:** For Gmail, use [App Passwords](https://support.google.com/accounts/answer/185833)

6. **Run the application**
   ```bash
   dotnet run
   ```

7. **Access the application**
   - Main site: `https://localhost:5001`
   - Hangfire Dashboard: `https://localhost:5001/hangfire`

---

## ⚙️ Configuration

### Logging Configuration

Serilog is pre-configured to write logs to:
- **Console** - Real-time colored output
- **Files** - `logs/log-YYYYMMDD.txt` (30-day retention)

Modify log levels in `Program.cs`:
```csharp
.MinimumLevel.Information()
.MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
```

### Background Jobs

Hangfire jobs are configured in `Program.cs`:
```csharp
RecurringJob.AddOrUpdate<BackgroundJobService>(
    "check-low-stock",
    service => service.CheckLowStockProducts(),
    Cron.Daily(9));  // 9 AM daily
```

Change schedule using [Cron expressions](https://crontab.guru/).

---

## 📁 Project Structure

```
SalesInventoryAnalyticsSystem/
│
├── src/
│   ├── SalesInventory.Core/              # Domain Layer
│   │   ├── Entities/                     # Domain entities
│   │   ├── DTOs/                         # Data transfer objects
│   │   ├── Exceptions/                   # Custom exceptions
│   │   ├── ViewModels/                   # View models
│   │   └── Mappings/                     # AutoMapper profiles
│   │
│   ├── SalesInventory.Infrastructure/     # Data Access Layer
│   │   ├── Data/                         # EF Core context
│   │   ├── Repositories/                 # Repository implementations
│   │   ├── Services/                     # Business logic services
│   │   ├── Identity/                     # Authentication
│   │   └── Interfaces/                   # Service interfaces
│   │
│   └── SalesInventory.Web/               # Presentation Layer
│       ├── Controllers/                  # MVC Controllers
│       ├── Views/                        # Razor views
│       ├── Middleware/                   # Custom middleware
│       ├── Filters/                      # Action filters
│       ├── wwwroot/                      # Static files
│       ├── appsettings.json              # Configuration
│       └── Program.cs                    # Application entry point
│
├── logs/                                 # Serilog output (ignored)
├── .gitignore
├── README.md
└── SalesInventoryAnalyticsSystem.sln
```

---

## 🔍 Features in Detail

### Dashboard Analytics

**Features:**
- Total revenue tracking
- Sales count monitoring
- Product inventory status
- 12-month revenue chart
- Top 5 selling products
- Critical stock warnings

### Product Management

**Features:**
- Full CRUD operations
- Supplier linkage
- Stock level monitoring
- Validation rules

### Sales Processing

**Features:**
- Multi-item sale creation
- Automatic stock deduction
- Customer assignment
- Insufficient stock prevention

### Background Jobs

**Jobs:**
- **Low Stock Checker (9 AM Daily)** - Email alerts for low inventory
- **Daily Sales Report (6 PM Daily)** - Revenue summary emails

---

## 🔒 Security

### Authentication
- **Password Hashing** - BCrypt via ASP.NET Core Identity
- **Secure Cookies** - HttpOnly, Secure flags
- **Session Management** - Automatic timeout

### Authorization
- **Role-Based Access Control** - Admin, Manager, Employee
- **Endpoint Protection** - `[Authorize]` attributes
- **View-Level Security** - Conditional rendering

### Data Protection
- **SQL Injection Prevention** - Parameterized queries (EF Core)
- **XSS Protection** - Razor automatic encoding
- **CSRF Protection** - Anti-forgery tokens
- **HTTPS Enforcement** - Redirect to HTTPS in production

---

## 📚 API Documentation

### Error Response Format (RFC 7807)

All API errors follow the standardized Problem Details format:

```json
{
  "type": "https://httpstatuses.com/404",
  "status": 404,
  "title": "Not Found",
  "detail": "Product with ID '999' was not found",
  "traceId": "0HN7RQUJP3QJ4:00000001"
}
```

### HTTP Status Codes

| Code | Exception | Description |
|------|-----------|-------------|
| 200 | - | Success |
| 400 | `BadRequestException` | Validation error |
| 401 | `UnauthorizedException` | Authentication required |
| 403 | `ForbiddenException` | Insufficient permissions |
| 404 | `NotFoundException` | Resource not found |
| 409 | `ConflictException` | Duplicate/conflict |
| 500 | `Exception` | Server error |

---

## 🚀 Deployment

### Azure App Service
```bash
dotnet publish -c Release -o ./publish
# Deploy via Azure Portal or Azure CLI
```

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "SalesInventory.Web.dll"]
```

### Production Checklist
- ✅ Update connection strings
- ✅ Configure email settings
- ✅ Set ASPNETCORE_ENVIRONMENT to Production
- ✅ Enable HTTPS
- ✅ Configure firewall rules
- ✅ Monitor logs

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👤 Author

**Hana Gouda**

- GitHub: [@YOUR_GITHUB_USERNAME](https://github.com/hanagouda)
- LinkedIn: [Your LinkedIn Profile](https://linkedin.com/in/hana-gouda)
- Email: hhanagouda@gmail.com

---

## 🙏 Acknowledgments

- Built as a comprehensive demonstration of enterprise-level ASP.NET Core development
- Implements industry best practices and modern design patterns
- Showcases production-ready code architecture

---

## 📊 Project Statistics

- **Lines of Code:** ~5,000+
- **Development Time:** 4 weeks
- **Technologies Used:** 10+
- **Design Patterns:** 7+
- **Architecture Layers:** 3

---

## 🎯 Learning Outcomes

This project demonstrates proficiency in:
- ✅ Clean Architecture & SOLID principles
- ✅ Repository & Unit of Work patterns
- ✅ ASP.NET Core MVC & Identity
- ✅ Entity Framework Core
- ✅ Background job processing (Hangfire)
- ✅ Structured logging (Serilog)
- ✅ Custom exception handling
- ✅ Role-based authorization
- ✅ Email service integration
- ✅ Real-time analytics

---

<div align="center">

**⭐ If you find this project helpful, please give it a star!**

Made with ❤️ by Hassan Hana

</div>
