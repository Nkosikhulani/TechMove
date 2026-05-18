namespace TechMove.Strategies
{
    public interface ICurrencyStrategy
    {
        string CurrencyCode { get; }
        decimal CalculateFinalCost(decimal baseCost);
    }
}