using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SalesInventory.Core.DTOs;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Core.Mappings;
using SalesInventory.Core.Services;
using SalesInventory.Infrastructure.Data;
using SalesInventory.Infrastructure.Interfaces;
using SalesInventory.Infrastructure.Repositories;
using SalesInventory.Infrastructure.Services;
using SalesInventory.Web.Filters;
using SalesInventory.Web.Middleware;
using Serilog;
using Serilog.Events;

// ✅ STEP 1: Configure Serilog BEFORE building the app
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithThreadId()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting Sales Inventory Analytics System");

    var builder = WebApplication.CreateBuilder(args);

    // ✅ STEP 2: Add Serilog to the builder
    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddControllersWithViews();

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("SalesInventoryConnection")));

    // Generic repository registration.
    builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

    // Specialized repositories.
    builder.Services.AddScoped<IProductRepository, ProductRepository>();
    builder.Services.AddScoped<ISaleRepository, SaleRepository>();

    // Services.
    builder.Services.AddScoped<ISaleService, SaleService>();
    builder.Services.AddScoped<IProductService, ProductService>();
    builder.Services.AddScoped<ISupplierService, SupplierService>();
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<BackgroundJobService>();

    builder.Services.Configure<EmailSettingsDto>(builder.Configuration.GetSection("EmailSettings"));
    builder.Services.AddScoped<IEmailService, EmailService>();
    builder.Services.AddSingleton(sp =>
        sp.GetRequiredService<IOptions<EmailSettingsDto>>().Value);

    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    builder.Services.AddHangfire(config =>
        config.UseSqlServerStorage(builder.Configuration.GetConnectionString("SalesInventoryConnection")));
    builder.Services.AddHangfireServer();

    builder.Services
        .AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    builder.Services.AddAutoMapper(typeof(MappingProfile));

    var app = builder.Build();


    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseMiddleware<ExceptionMiddleware>();
    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseStaticFiles();

    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAuthorizationFilter() }
    });

    RecurringJob.AddOrUpdate<BackgroundJobService>(
        "check-low-stock",
        service => service.CheckLowStockProducts(),
        Cron.Daily(9));

    RecurringJob.AddOrUpdate<BackgroundJobService>(
        "daily-sales-report",
        service => service.GenerateDailySalesReport(),
        Cron.Daily(18));

    using (var scope = app.Services.CreateScope())
    {
        await RoleSeeder.SeedAsync(scope.ServiceProvider);
    }

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    Log.Information("Application started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.Information("Shutting down Sales Inventory Analytics System");
    await Log.CloseAndFlushAsync();
}