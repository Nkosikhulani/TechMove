using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TechMove.Data;
using TechMove.Models;
using TechMove.Services;
using TechMove.Strategies;

namespace TechMove.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly AppDbContext _context;
        private readonly BillingContext _billingContext;
        private readonly ICurrencyExchangeService _exchangeService;
        private readonly HttpClient _httpClient;

        public ServiceRequestController(AppDbContext context, BillingContext billingContext, ICurrencyExchangeService exchangeService, HttpClient httpClient)
        {
            _context = context;
            _billingContext = billingContext;
            _exchangeService = exchangeService;
            _httpClient = httpClient;
        }

        // GET: ServiceRequest/Create
        [HttpGet]
        public IActionResult Create(int contractId)
        {
            var contract = _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefault(c => c.Id == contractId);

            if (contract == null)
            {
                return NotFound("The associated contract entity could not be located.");
            }

            SetupViewBagFields(contractId, contract);

            // Initialize the expected domain model view model matching your view declaration
            var model = new ServiceRequestCreateModel
            {
                ContractId = contractId,
                Description = string.Empty
            };

            return View(model);
        }

        // Unified POST: processes incoming data and safely manages state return natively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateModel vm)
        {
            if (vm == null) return BadRequest("Form transmission view-model data payload is null.");

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == vm.ContractId);

            if (contract == null) return NotFound("The contract linked to this submission could not be verified.");

            // Core Contract Status Validation Guard
            if (contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("", "Cannot log service requests against contracts that are currently Expired or On Hold.");
            }

            // Return the View natively instead of Redirecting to preserve full ModelState dictionary validation keys
            if (!ModelState.IsValid)
            {
                SetupViewBagFields(vm.ContractId, contract);
                return View(vm);
            }

            try
            {
                // Process and stream upload file parameters natively
                var savedProviderPath = await SaveUploadedPdf(vm.UploadedFile);

                // Strategy routing pattern selection rules
                string clientRegion = contract.Client?.Region?.ToUpper() ?? "ZAR";

                switch (clientRegion)
                {
                    case "US":
                    case "USD":
                        decimal dynamicLiveRate;
                        try
                        {
                            dynamicLiveRate = await _exchangeService.GetUsdToZarRateAsync();
                        }
                        catch (Exception)
                        {
                            dynamicLiveRate = 18.45m; // Fallback rate matrix spec
                        }
                        _billingContext.SetStrategy(new UsdCurrencyStrategy(dynamicLiveRate));
                        break;

                    case "EU":
                    case "EUR":
                        _billingContext.SetStrategy(new EurCurrencyStrategy());
                        break;

                    default:
                        _billingContext.SetStrategy(new ZarCurrencyStrategy());
                        break;
                }

                // Core Engine Computations


                decimal calculatedFinalPrice = _billingContext.ExecuteCalculation(vm.AmountInUsd);
                string formattedCurrencyCode = _billingContext.GetCurrencyCode();

                var request = new ServiceRequest
                {
                    ContractId = vm.ContractId,
                    Description = $"{vm.Description} ({formattedCurrencyCode} Regional Rate Applied)",
                    Cost = calculatedFinalPrice,
                    Status = "Pending Processing",

                    // UPDATED: Save the path to DocumentPath instead of DocumentationAsset
                    DocumentPath = savedProviderPath
                };

                _context.ServiceRequests.Add(request);
                await _context.SaveChangesAsync();
         

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Capture system anomalies safely inside ModelState and pass back out smoothly without wiping variables
                ModelState.AddModelError("", $"Billing Engine Exception Encountered: {ex.Message}");
                SetupViewBagFields(vm.ContractId, contract);
                return View(vm);
            }
        }

        private void SetupViewBagFields(int contractId, Contract? contract)
        {
            ViewBag.ContractId = contractId;
            ViewBag.ClientRegion = contract?.Client?.Region ?? "ZAR";
        }

        private async Task<string?> SaveUploadedPdf(IFormFile? uploadedFile)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
                return null;

            var fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
            if (fileExtension != ".pdf")
                throw new InvalidOperationException("Strict system processing validation requires PDF formatting assets only.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var completeServerPath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(completeServerPath, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(stream);
            }

            return "/uploads/" + uniqueFileName;
        }
    }
}