namespace TechMove.Strategies
{
    public class UsdCurrencyStrategy : ICurrencyStrategy
    {
        private readonly decimal _exchangeRate;

        // Interface property implementation
        public string CurrencyCode => "USD";

        // Constructor accepting the live conversion rate
        public UsdCurrencyStrategy(decimal liveExchangeRate)
        {
            _exchangeRate = liveExchangeRate;
        }

        // Interface method implementation matching CS0535 requirements
        public decimal CalculateFinalCost(decimal baseCost)
        {
            // Convert using the live rate and apply the 1.5% international cross-border fee
            decimal converted = baseCost * _exchangeRate;
            return converted * 1.015m;
        }
    }
}