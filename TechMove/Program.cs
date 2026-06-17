using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TechMove.Data;
using TechMove.Factories;
using TechMove.Models;
using TechMove.Services;
using TechMove.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. JWT Authentication Configuration
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
            ValidateIssuer = false, // Set to true in production
            ValidateAudience = false // Set to true in production
        };
    });

// 2. Database Context (Uses SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Application Services
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<ICurrencyExchangeService, CurrencyExchangeService>();
builder.Services.AddScoped<IContractWorkflowService, ContractWorkflowService>();
builder.Services.AddScoped<IContractFactory, LogisticsContractFactory>();

// 4. Strategy Pattern
builder.Services.AddScoped<ICurrencyStrategy, DefaultCurrencyStrategy>();
builder.Services.AddScoped<BillingContext>(sp =>
{
    var strategy = sp.GetRequiredService<ICurrencyStrategy>();
    return new BillingContext(strategy);
});

var app = builder.Build();

// Automated Database Migration and Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Migrate() creates the DB if it doesn't exist and applies pending migrations
        context.Database.Migrate();

        // Seed initial data
        DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        // Log the error; in a real app, use a proper logging framework
        Console.WriteLine($"Database migration/seeding error: {ex.Message}");
    }
}

// Pipeline Configuration
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();