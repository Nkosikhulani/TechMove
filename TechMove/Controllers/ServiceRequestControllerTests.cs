using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TechMove.Controllers;
using TechMove.Models;
using TechMove.Services;
using Xunit;

namespace TechMove.Tests
{
    public class ServiceRequestControllerTests
    {
        private readonly Mock<IServiceRequestService> _mockRequestService;
        private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;

        public ServiceRequestControllerTests()
        {
            _mockRequestService = new Mock<IServiceRequestService>();
            _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        }

        [Fact]
        public async Task Create_PostAction_CallsServiceAndRedirects()
        {
            // 1. Arrange
            var viewModel = new ServiceRequestCreateModel
            {
                ContractId = 101,
                Description = "Express Route Courier",
                AmountInUsd = 100.00m
            };

            // Setup the mock to return a dummy contract when requested
            var dummyContract = new Contract { Id = 101, Status = "Active" };
            _mockRequestService.Setup(s => s.GetContractByIdAsync(101))
                               .ReturnsAsync(dummyContract);

            // Instantiate Controller with the mocked services
            var controller = new ServiceRequestController(
                _mockRequestService.Object,
                _mockHttpClientFactory.Object);

            // 2. Act
            var result = await controller.Create(viewModel);

            // 3. Assert
            _mockRequestService.Verify(s => s.ProcessAndSaveRequestAsync(
                It.IsAny<ServiceRequestCreateModel>(),
                It.IsAny<Contract>()),
                Times.Once);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal("Home", redirectResult.ControllerName);
        }
    }
}