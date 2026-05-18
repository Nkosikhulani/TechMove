using System.Collections.Generic;

namespace TechMove.Models
{
    public class ExchangeRateDto
    {
        public Dictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>();
    }
}