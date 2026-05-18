namespace TechMove.Strategies
{
    public class EurCurrencyStrategy : ICurrencyStrategy
    {
        public string CurrencyCode => "EUR";

        public decimal CalculateFinalCost(decimal baseCost)
        {
            // Example fixed mapping conversion rule for EUR
            return baseCost * 0.050m;
        }
    }
}