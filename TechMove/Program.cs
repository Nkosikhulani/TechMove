using Microsoft.EntityFrameworkCore;
using System;
using TechMove.Data;      // Access to AppDbContext and DbInitializer
using TechMove.Factories; // Access to IContractFactory & LogisticsContractFactory
using TechMove.Models;    // Access to your model entities
using TechMove.Services;  // Access to IContractWorkflowService & ContractWorkflowService
using TechMove.Strategies;// Access to your Strategy Pattern components

var builder = WebApplication.CreateBuilder(args);

// Add services to the MVC engine container.
builder.Services.AddControllersWithViews();

// 1. Database Context Lifetime Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ====================================================================
// ASYNC HTTP CLIENT & CURRENCY ENGINE REGISTRATION (Phase 2 Requirement)
// ====================================================================
// Registers the global, managed HttpClient factory infrastructure
builder.Services.AddHttpClient();

// Registers our custom asynchronous live exchange data service
builder.Services.AddScoped<ICurrencyExchangeService, CurrencyExchangeService>();
// ====================================================================

// 2. Register State Machine Workflow Validation (Step 3 Requirement)
builder.Services.AddScoped<IContractWorkflowService, ContractWorkflowService>();

// 3. Register Factory Pattern Engine (Step 2 Requirement)
builder.Services.AddScoped<IContractFactory, LogisticsContractFactory>();

// 4. Register Strategy Pattern Components for Currency Conversions (Option A)
builder.Services.AddScoped<ICurrencyStrategy, DefaultCurrencyStrategy>();
builder.Services.AddScoped<BillingContext>(sp =>

{
    var defaultStrategy = sp.GetRequiredService<ICurrencyStrategy>();
    return new BillingContext(defaultStrategy);
});

var app = builder.Build();

// ====================================================================
// AUTOMATED DATABASE SEED ENGINE LOGIC
// ====================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        TechMove.Data.DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding the database tables: {ex.Message}");
    }
}
// ====================================================================

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// ====================================================================
// BASELINE STRATEGY DEPLOYMENTS
// ====================================================================

public class DefaultCurrencyStrategy : ICurrencyStrategy
{
    public string CurrencyCode => "USD";

    public decimal CalculateFinalCost(decimal baseCost)
    {
        return baseCost;
    }
}