using System;

namespace TechMove.Models
{
    public class FreightContract : Contract, IContract
    {
        public string TransportMode { get; set; }

        public bool Validate()
        {
            return StartDate < EndDate && !string.IsNullOrEmpty(TransportMode);
        }
    }
} 