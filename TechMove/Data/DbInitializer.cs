using System;
using System.Linq;
using TechMove.Models;

namespace TechMove.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Ensure the database exists and is fully migrated
            context.Database.EnsureCreated();

            // Check if clients already exist. If yes, the database is already seeded.
            if (context.Clients.Any())
            {
                return;
            }

            // 1. Seed Mock Client Portfolios with varying regional profiles
            var clients = new Client[]
            {
                new Client { Name = "Durban Freight Dynamics", ContactDetails = "info@dbnfreight.co.za", Region = "ZA" },
                new Client { Name = "Atlas Global Logistics Inc.", ContactDetails = "operations@atlasglobal.com", Region = "US" },
                new Client { Name = "EuroTrans Border Spedition", ContactDetails = "support@eurotrans.eu", Region = "EU" }
            };

            context.Clients.AddRange(clients);
            context.SaveChanges();

            // 2. Seed an initial active Contract for the local client to display out-of-the-box data
            var durbanClient = context.Clients.First(c => c.Region == "ZA");
            var initialContract = new Contract
            {
                ClientId = durbanClient.Id,
                ServiceLevel = "Premium SLA",
                Status = "Active",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(12)
            };

            context.Contracts.Add(initialContract);
            context.SaveChanges();
        }
    }
}