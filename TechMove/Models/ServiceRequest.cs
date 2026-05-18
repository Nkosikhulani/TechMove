using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public string Status { get; set; } = string.Empty;

        [NotMapped]
        public decimal BaseCost { get; set; }

        // Maps the C# string directly to the newly added [Document] SQL database column
        [Column("Document")]
        public string? DocumentPath { get; set; }
    }
}