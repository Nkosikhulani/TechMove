namespace TechMove.Strategies
{
    public class ZarCurrencyStrategy : ICurrencyStrategy
    {
        public string CurrencyCode => "ZAR";

        public decimal CalculateFinalCost(decimal baseCost)
        {
            return baseCost; // Local rate remains 1:1
        }
    }
}