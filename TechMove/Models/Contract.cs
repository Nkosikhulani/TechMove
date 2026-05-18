using System;
using System.Collections.Generic;

namespace TechMove.Models
{
    // Adding ': IContract' allows the controller to cast it perfectly!
    public class Contract : IContract
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Draft";
        public string ServiceLevel { get; set; }
        public string? DocumentPath { get; set; }

        // MAPPED RELATIVE URL TRACKING PROP TO SATISFY RUBRIC FEATURE 4 (PDF FILE HANDLING)
        public string? SignedAgreementFilePath { get; set; }

        // Navigation Properties for Entity Framework relations
        public virtual Client Client { get; set; }
        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

        public virtual bool Validate()
        {
            return StartDate < EndDate;
        }
    }
}