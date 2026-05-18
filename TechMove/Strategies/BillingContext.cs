using System;

namespace TechMove.Strategies
{
    public class BillingContext
    {
        private ICurrencyStrategy _strategy;

        // NEW: Default parameterless constructor initializing with a baseline local strategy
        public BillingContext()
        {
            _strategy = new ZarCurrencyStrategy();
        }

        // Overloaded constructor initialized with a baseline strategy (great for unit testing!)
        public BillingContext(ICurrencyStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        // This method allows your ServiceRequestController to swap strategies at runtime!
        public void SetStrategy(ICurrencyStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public string GetCurrencyCode() => _strategy.CurrencyCode;

        public decimal ExecuteCalculation(decimal baseCost)
        {
            return _strategy.CalculateFinalCost(baseCost);
        }
    }
}