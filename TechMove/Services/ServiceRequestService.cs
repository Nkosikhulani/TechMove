using Microsoft.EntityFrameworkCore; // Required for Include and FirstOrDefaultAsync
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using TechMove.Data;
using TechMove.Models;
using TechMove.Strategies;

namespace TechMove.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly AppDbContext _context;
        private readonly BillingContext _billingContext;
        private readonly ICurrencyExchangeService _exchangeService;

        public ServiceRequestService(AppDbContext context, BillingContext billingContext, ICurrencyExchangeService exchangeService)
        {
            _context = context;
            _billingContext = billingContext;
            _exchangeService = exchangeService;
        }

        // ADD THIS: Offload the DB lookup to the Service Layer
        public async Task<Contract?> GetContractByIdAsync(int contractId)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == contractId);
        }

        public async Task ProcessAndSaveRequestAsync(ServiceRequestCreateModel vm, Contract contract)
        {
            // Business Rule Check (Moved from Controller to Service)
            if (contract.Status == "Expired" || contract.Status == "On Hold")
                throw new InvalidOperationException("Cannot log requests against inactive contracts.");

            string region = contract.Client?.Region?.ToUpper() ?? "ZAR";

            // Strategy Selection
            switch (region)
            {
                case "US":
                case "USD":
                    decimal rate = await _exchangeService.GetUsdToZarRateAsync();
                    _billingContext.SetStrategy(new UsdCurrencyStrategy(rate));
                    break;
                case "EU":
                case "EUR":
                    _billingContext.SetStrategy(new EurCurrencyStrategy());
                    break;
                default:
                    _billingContext.SetStrategy(new ZarCurrencyStrategy());
                    break;
            }

            // File Handling
            string? filePath = await SaveFileAsync(vm.UploadedFile);

            var request = new ServiceRequest
            {
                ContractId = vm.ContractId,
                Description = $"{vm.Description} ({_billingContext.GetCurrencyCode()} Regional Rate Applied)",
                Cost = _billingContext.ExecuteCalculation(vm.AmountInUsd),
                Status = "Pending Processing",
                DocumentPath = filePath
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        private async Task<string?> SaveFileAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
                throw new InvalidOperationException("Only PDF files allowed.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}.pdf";
            var path = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/uploads/" + fileName;
        }
    }
}