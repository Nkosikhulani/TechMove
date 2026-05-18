using System.Collections.Generic;

namespace TechMove.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactDetails { get; set; }
        public string Region { get; set; }

        // Both sides must use the explicit global mapping path to stay safe
        public virtual ICollection<global::TechMove.Models.Contract> Contracts { get; set; } = new List<global::TechMove.Models.Contract>();
    }
}