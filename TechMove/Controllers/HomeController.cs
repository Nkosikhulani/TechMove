using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TechMove.Data;
using TechMove.Models;
using TechMove.Services;

namespace TechMove.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICurrencyExchangeService _exchangeService;

        public HomeController(AppDbContext context, ICurrencyExchangeService exchangeService)
        {
            _context = context;
            _exchangeService = exchangeService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(DateTime? startDateFrom, DateTime? endDateTo, string selectedStatus)
        {
            try
            {
                decimal liveZarRate = await _exchangeService.GetUsdToZarRateAsync();
                ViewBag.LiveExchangeRate = liveZarRate;
            }
            catch (Exception)
            {
                ViewBag.LiveExchangeRate = 18.45m;
            }

            var filterModel = new ContractFilterViewModel
            {
                StartDateFrom = startDateFrom,
                EndDateTo = endDateTo,
                SelectedStatus = selectedStatus
            };

            // Using string inclusion paths cleanly safely maps relational data streams with fixed pluralization
            var clientsQuery = _context.Clients
                .Include("Contracts.ServiceRequests")
                .AsQueryable();

            if (!string.IsNullOrEmpty(selectedStatus))
            {
                clientsQuery = clientsQuery.Where(c => c.Contracts.Any(ct => ct.Status == selectedStatus));
            }

            if (startDateFrom.HasValue)
            {
                clientsQuery = clientsQuery.Where(c => c.Contracts.Any(ct => ct.StartDate >= startDateFrom.Value));
            }

            if (endDateTo.HasValue)
            {
                clientsQuery = clientsQuery.Where(c => c.Contracts.Any(ct => ct.EndDate <= endDateTo.Value));
            }

            var results = await clientsQuery.ToListAsync();

            if (!string.IsNullOrEmpty(selectedStatus) || startDateFrom.HasValue || endDateTo.HasValue)
            {
                foreach (var client in results)
                {
                    if (client.Contracts != null)
                    {
                        client.Contracts = client.Contracts
                            .Where(ct => (string.IsNullOrEmpty(selectedStatus) || ct.Status == selectedStatus) &&
                                         (!startDateFrom.HasValue || ct.StartDate >= startDateFrom.Value) &&
                                         (!endDateTo.HasValue || ct.EndDate <= endDateTo.Value))
                            .ToList();
                    }
                }
                results = results.Where(c => c.Contracts != null && c.Contracts.Any()).ToList();
            }

            filterModel.FilteredClients = results;
            return View(filterModel);
        }

        [HttpGet]
        public IActionResult DownloadDocument(int requestId)
        {
            // Fetch the request object instance directly from the context tracking stream
            var request = _context.ServiceRequests.FirstOrDefault(r => r.Id == requestId);

            // FIXED: Directly reading DocumentPath property mapped via data annotations to the SQL 'Document' column
            if (request == null || string.IsNullOrEmpty(request.DocumentPath))
            {
                return NotFound("The requested SLA document attachment could not be located on the system server.");
            }

            var relativePath = request.DocumentPath.TrimStart('/');
            var absoluteDiskPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

            if (!System.IO.File.Exists(absoluteDiskPath))
            {
                return NotFound("The physical file asset is missing from the server directory repository storage.");
            }

            var fileBytes = System.IO.File.ReadAllBytes(absoluteDiskPath);
            return File(fileBytes, "application/pdf", $"SLA_Attachment_SR{request.Id}.pdf");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}