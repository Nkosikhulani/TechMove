using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TechMove.Models;
using TechMove.Services;

namespace TechMove.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _requestService;
        private readonly IHttpClientFactory _httpClientFactory;

        public ServiceRequestController(
            IServiceRequestService requestService,
            IHttpClientFactory httpClientFactory)
        {
            _requestService = requestService;
            _httpClientFactory = httpClientFactory;
        }

        // GET: Loads the form when the user clicks the link
        [HttpGet]
        public IActionResult Create(int contractId)
        {
            var vm = new ServiceRequestCreateModel { ContractId = contractId };
            return View(vm);
        }

        // POST: Processes the form data when the user submits
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var contract = await _requestService.GetContractByIdAsync(vm.ContractId);

                if (contract == null)
                {
                    ModelState.AddModelError("", "Contract not found.");
                    return View(vm);
                }

                await _requestService.ProcessAndSaveRequestAsync(vm, contract);
                return RedirectToAction("Index", "Home");
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", $"Engine Error: {ex.Message}");
                return View(vm);
            }
        }

        // PATCH: Updates the contract status via API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var payload = new { status = status };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            // This URL points to the backend API container
            var response = await client.PatchAsync($"http://glms-backend-api/api/contracts/{id}/status", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Failed to update contract status.");
            return View("Error");
        }
    }
}