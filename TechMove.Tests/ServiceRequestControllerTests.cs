using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using TechMove.Controllers;
using TechMove.Data;
using TechMove.Models;
using TechMove.Services;
using TechMove.Strategies;
using Xunit;

namespace TechMove.Tests
{
    public class ServiceRequestControllerTests : IDisposable
    {
        private readonly AppDbContext _context;
        private readonly Mock<ICurrencyExchangeService> _mockExchangeService;
        private readonly BillingContext _billingContext;
        private readonly HttpClient _httpClient; // Add this field

        public ServiceRequestControllerTests()
        {
            // Set up a clean, isolated In-Memory Database for each test run
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _mockExchangeService = new Mock<ICurrencyExchangeService>();

            // Initialize BillingContext using its default parameterless constructor
            _billingContext = new BillingContext();
            _httpClient = new HttpClient(); // Initialize HttpClient
        }

        [Fact]
        public async Task Create_PostAction_ForUsRegion_AppliesExchangeRateAndRedirects()
        {
            // 1. Arrange: Seed mock data into our temporary database with required schema properties
            var client = new Client
            {
                Id = 1,
                Name = "Atlas Logistics",
                Region = "US",
                ContactDetails = "info@atlaslogistics.com" // Settles the EF Core client schema requirement
            };

            var contract = new Contract
            {
                Id = 101,
                ClientId = 1,
                Client = client,
                Status = "Active",
                ServiceLevel = "Standard SLA" // Settles the EF Core contract schema requirement
            };

            _context.Clients.Add(client);
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            // Mock the external currency API to return a fixed rate (e.g., 18.00)
            _mockExchangeService
                .Setup(service => service.GetUsdToZarRateAsync())
                .ReturnsAsync(18.00m);

            var controller = new ServiceRequestController(_context, _billingContext, _mockExchangeService.Object, _httpClient);

            // 2. Act: Simulate filling out the frontend form for a $100 base cost service
            var viewModel = new ServiceRequestCreateModel
            {
                ContractId = 101,
                Description = "Express Route Courier",
                AmountInUsd = 100.00m,
                UploadedFile = null
            };
            var result = await controller.Create(viewModel);

            // 3. Assert: Verify the controller redirects back to the Home Dashboard
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal("Home", redirectResult.ControllerName);

            // Assert: Verify the record was modified by the strategy and saved accurately
            var savedRequest = await _context.ServiceRequests.FirstOrDefaultAsync(r => r.ContractId == 101);
            Assert.NotNull(savedRequest);

            // Expected Math Check: (100.00 * 18.00) * 1.015 international fee = 1827.00
            Assert.Equal(1827.00m, savedRequest.Cost);
            Assert.Contains("(USD Regional Rate Applied)", savedRequest.Description);
            Assert.Equal("Pending Processing", savedRequest.Status);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}