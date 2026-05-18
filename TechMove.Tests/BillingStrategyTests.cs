using System;
using Xunit;
using TechMove.Strategies; // Points to your strategy implementations

namespace TechMove.Tests
{
    public class BillingStrategyTests
    {
        [Fact]
        public void ZarStrategy_ShouldReturnCostWithOneToOneRatio()
        {
            // Arrange
            var strategy = new ZarCurrencyStrategy();
            decimal baseCost = 1000.00m;

            // Act
            decimal actualCost = strategy.CalculateFinalCost(baseCost);

            // Assert
            Assert.Equal(1000.00m, actualCost);
            Assert.Equal("ZAR", strategy.CurrencyCode);
        }

        [Theory]
        [InlineData(100.00, 18.50, 1877.75)] // (100 * 18.50) * 1.015 = 1877.75
        [InlineData(50.00, 18.00, 913.50)]   // (50 * 18.00) * 1.015 = 913.50
        public void UsdStrategy_ShouldApplyExchangeRateAndCrossBorderFee(decimal baseCost, decimal liveRate, decimal expectedCost)
        {
            // Arrange
            var strategy = new UsdCurrencyStrategy(liveRate);

            // Act
            decimal actualCost = strategy.CalculateFinalCost(baseCost);

            // Assert
            Assert.Equal(expectedCost, actualCost, 2); // Validates up to 2 decimal places
            Assert.Equal("USD", strategy.CurrencyCode);
        }

        [Fact]
        public void BillingContext_ShouldDynamicallySwapStrategiesAtRuntime()
        {
            // Arrange & Act with ZAR Baseline
            var context = new BillingContext(new ZarCurrencyStrategy());

            // Assert Initial State
            Assert.Equal("ZAR", context.GetCurrencyCode());
            Assert.Equal(500m, context.ExecuteCalculation(500m));

            // Act: Dynamically swap strategy to USD mid-lifecycle
            decimal mockLiveApiRate = 18.00m;
            context.SetStrategy(new UsdCurrencyStrategy(mockLiveApiRate));

            // Assert Mutated Behavioral State
            Assert.Equal("USD", context.GetCurrencyCode());

            // Calculation check: (100 * 18.00) * 1.015 = 1827.00
            Assert.Equal(1827.00m, context.ExecuteCalculation(100m), 2);
        }
    }
}