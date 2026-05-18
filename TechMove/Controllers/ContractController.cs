using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Required for IFormFile
using Microsoft.AspNetCore.Hosting; // Required for IWebHostEnvironment
using System;
using System.IO; // Required for Path and File stream handling
using System.Linq;
using TechMove.Data;
using TechMove.Factories;
using TechMove.Models;
using TechMove.Services;

namespace TechMove.Controllers
{
    public class ContractController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IContractFactory _contractFactory;
        private readonly IContractWorkflowService _workflowService;
        private readonly IWebHostEnvironment _environment; // Added for folder paths

        // Update Constructor to inject IWebHostEnvironment
        public ContractController(
            AppDbContext context,
            IContractFactory contractFactory,
            IContractWorkflowService workflowService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _contractFactory = contractFactory;
            _workflowService = workflowService;
            _environment = environment; // Setup assignment
        }

        // GET: Contract/EditUpload/5
        [HttpGet]
        public IActionResult EditUpload(int id)
        {
            var contract = _context.Contracts.Find(id);
            if (contract == null)
            {
                return NotFound("The requested contract framework could not be located.");
            }
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUpload(int id, IFormFile pdfFile)
        {
            var contract = _context.Contracts.Find(id);
            if (contract == null) return NotFound();

            if (pdfFile != null && pdfFile.Length > 0)
            {
                try
                {
                    // 1. Strict PDF File Extension Validation
                    var fileExtension = Path.GetExtension(pdfFile.FileName).ToLowerInvariant();
                    if (fileExtension != ".pdf")
                    {
                        ModelState.AddModelError("", "Validation Mismatch: Only standard PDF documents (.pdf) are permitted.");
                        return View(contract);
                    }

                    // 2. Setup safe physical storage directories
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // 3. Apply unique Guid sequence to protect against local filesystem overwrites
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(pdfFile.FileName);
                    string fullStoragePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // 4. Save file payload chunk directly onto the server disk stream
                    using (var stream = new FileStream(fullStoragePath, FileMode.Create))
                    {
                        pdfFile.CopyTo(stream);
                    }

                    // 5. Cleanup task: Safely delete the old physical file if it exists to maintain clean disk storage
                    if (!string.IsNullOrEmpty(contract.DocumentPath))
                    {
                        string oldFilePath = Path.Combine(_environment.WebRootPath, contract.DocumentPath.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Map the fresh relative path string back to your structural column property
                    contract.DocumentPath = "/uploads/" + uniqueFileName;

                    _context.Contracts.Update(contract);
                    _context.SaveChanges();

                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"File Persistence System Exception: {ex.Message}");
                }
            }
            else
            {
                ModelState.AddModelError("", "Please select an authentic PDF file upload payload before choosing to save changes.");
            }

            return View(contract);
        }

        // ====================================================================
        // FIXED LOGIC LOOP: Added Missing GET Route Handler for Contract/Create
        // ====================================================================
        // GET: Contract/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Seed the view context dropdown matrix array out to your UI selectors
            ViewBag.Clients = _context.Clients.ToList();
            return View();
        }

        // POST: Contract/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string contractType, int clientId, string serviceLevel, string specialParameter, IFormFile pdfFile)
        {
            try
            {
                // 1. Use the Factory Pattern to safely instantiate the object
                IContract newContractInterface = _contractFactory.BuildInitialContract(contractType, clientId, serviceLevel);

                if (newContractInterface is FreightContract freightContract)
                {
                    freightContract.TransportMode = specialParameter ?? "Road";
                }
                else if (newContractInterface is WarehouseContract warehouseContract)
                {
                    if (decimal.TryParse(specialParameter, out var capacity))
                    {
                        warehouseContract.StorageCapacity = capacity;
                    }
                    else
                    {
                        warehouseContract.StorageCapacity = 0;
                    }
                }

                var concreteContract = (TechMove.Models.Contract)newContractInterface;

                // 2. Handle File Upload Logic (Criterion 4 Requirements)
                if (pdfFile != null && pdfFile.Length > 0)
                {
                    // Strict validation: check extension type
                    var fileExtension = Path.GetExtension(pdfFile.FileName).ToLowerInvariant();
                    if (fileExtension != ".pdf")
                    {
                        ModelState.AddModelError("", "Strict Validation Error: Only PDF files (.pdf) are permitted.");
                        ViewBag.Clients = _context.Clients.ToList();
                        return View();
                    }

                    // Setup system folder structure (wwwroot/uploads)
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Robust handling: Generate a completely unique identifier to avoid naming conflicts
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(pdfFile.FileName);
                    string fullStoragePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Write stream chunk directly to server directory
                    using (var stream = new FileStream(fullStoragePath, FileMode.Create))
                    {
                        pdfFile.CopyTo(stream);
                    }

                    // Map the relative string path to your existing database column property
                    concreteContract.DocumentPath = "/uploads/" + uniqueFileName;
                }

                // 3. Run the Workflow Validation and State Machine Logic
                bool isValidAndActivated = _workflowService.ActivateContract(newContractInterface);

                if (!isValidAndActivated)
                {
                    ModelState.AddModelError("", "The contract failed validation rules and could not be activated.");
                    ViewBag.Clients = _context.Clients.ToList();
                    return View();
                }

                // 4. Persist everything to the database
                _context.Contracts.Add(concreteContract);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An enterprise system error occurred: {ex.Message}");
                ViewBag.Clients = _context.Clients.ToList();
                return View();
            }
        }
    }
}