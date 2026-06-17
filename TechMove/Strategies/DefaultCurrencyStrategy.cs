using TechMove.Strategies;

namespace TechMove.Strategies
{
    public class DefaultCurrencyStrategy : ICurrencyStrategy
    {
        public string CurrencyCode => "USD";

        public decimal CalculateFinalCost(decimal baseCost)
        {
            return baseCost;
        }
    }
}