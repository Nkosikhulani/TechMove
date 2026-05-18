using System;

namespace TechMove.Models
{
    public interface IContract
    {
        int Id { get; set; }
        int ClientId { get; set; }
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
        string Status { get; set; }
        string ServiceLevel { get; set; }

        bool Validate();
    }
}