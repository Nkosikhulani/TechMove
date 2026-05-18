using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TechMove.Models
{
    public class ServiceRequestCreateModel
    {
        [Required]
        public int ContractId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal AmountInUsd { get; set; }

        public IFormFile UploadedFile { get; set; }
    }
}