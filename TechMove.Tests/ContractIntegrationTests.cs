using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using Xunit;

namespace TechMove.Tests
{
    // WebApplicationFactory<Program> hosts your API in memory
    public class ContractIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ContractIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetContracts_ReturnsSuccessAndData()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/ServiceRequest");

            // Assert
            // 1. Verify HTTP 200 OK
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // 2. Verify response is JSON and not null
            var content = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrEmpty(content));
            Assert.Contains("application/json", response.Content.Headers.ContentType.ToString());
        }
    }
}