using System;

namespace TechMove.Strategies
{
    public class BillingContext
    {
        private ICurrencyStrategy _strategy;

        public BillingContext()
        {
            _strategy = new ZarCurrencyStrategy();
        }

        public BillingContext(ICurrencyStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public void SetStrategy(ICurrencyStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        // Logic moved here to clean up the Controller/Service
        public void SetStrategyByRegion(string region, decimal usdToZarRate)
        {
            _strategy = region.ToUpper() switch
            {
                "US" or "USD" => new UsdCurrencyStrategy(usdToZarRate),
                "EU" or "EUR" => new EurCurrencyStrategy(),
                _ => new ZarCurrencyStrategy()
            };
        }

        public string GetCurrencyCode() => _strategy.CurrencyCode;

        public decimal ExecuteCalculation(decimal baseCost)
        {
            return _strategy.CalculateFinalCost(baseCost);
        }
    }
}