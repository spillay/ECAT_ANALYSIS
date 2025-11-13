using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Data;
using Nop.Services.Customers;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Models;
using System.Text.RegularExpressions;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.Core.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class RequiredDocumentTypesController : Controller
    {
        private readonly IRepository<RequiredDocumentType> _documentTypeRepo;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly ILogger _logger;

        public RequiredDocumentTypesController(
            IRepository<RequiredDocumentType> documentTypeRepo,
            IWorkContext workContext,
            ICustomerService customerService,
            ILogger logger)
        {
            _documentTypeRepo = documentTypeRepo;
            _workContext = workContext;
            _customerService = customerService;
            _logger = logger;
        }

        /// <summary>
        /// Gets all available document types from database (both system-defined and custom)
        /// </summary>
        private async Task<List<string>> GetDocumentDisplayNamesAsync()
        {
            var documentNames = new List<string>();

            try
            {
                // Get system-defined document types from database
                var systemDocTypes = _documentTypeRepo.Table
                    .Where(x => x.IsActive && x.IsSystemDefined)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => x.DisplayName)
                    .ToList();

                documentNames.AddRange(systemDocTypes);

                Console.WriteLine($"Loaded {documentNames.Count} system documents from database");

                // If no documents were loaded from database, use fallback
                if (documentNames.Count == 0)
                {
                    Console.WriteLine("No documents found in database, using fallback documents");
                    documentNames = GetDefaultDocumentTypes();
                }
            }
            catch (Exception ex)
            {
                // Log the exception and fall back to hardcoded document types
                Console.WriteLine($"Database error in GetDocumentDisplayNamesAsync: {ex.Message}");
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                documentNames = GetDefaultDocumentTypes();
                Console.WriteLine($"Using fallback documents: {documentNames.Count} items");
            }

            // Get custom document types from database if customer is registered
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer != null && !await _customerService.IsGuestAsync(customer))
                {
                    // Get custom document types for this customer from database
                    var customDocTypes = _documentTypeRepo.Table
                        .Where(x => x.IsActive && !x.IsSystemDefined && x.CreatedByCustomerId == customer.Id)
                        .OrderBy(x => x.DisplayOrder)
                        .Select(x => x.DisplayName)
                        .ToList();

                    documentNames.AddRange(customDocTypes);

                    Console.WriteLine($"Loaded {customDocTypes.Count} custom documents from database for customer {customer.Id}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading custom documents or customer context: {ex.Message}");
            }

            return documentNames;
        }

        /// <summary>
        /// Gets the default hardcoded document types as fallback when database table doesn't exist
        /// </summary>
        private static List<string> GetDefaultDocumentTypes()
        {
            return new List<string>
            {
                "CIPC Registration Documents",
                "B-BBEE Certificates/Sworn Affidavit",
                "South African Identification Document",
                "Letter from the Doctor Confirming Disability",
                "Proof of Residence in the form of a Municipal Bill",
                "Letter from the Recognized Council confirming the business address of the bidder",
                "Other relevant Documents"
            };
        }

        [HttpGet]
        [Route("plugins/sita.core/required-documents/available")]
        public async Task<IActionResult> GetAvailableDocuments()
        {
            try
            {
                var allDocuments = await GetDocumentDisplayNamesAsync();
                Console.WriteLine($"GetAvailableDocuments returning {allDocuments.Count} documents");
                return Json(allDocuments);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAvailableDocuments: {ex.Message}");
                // Return fallback documents even if there's an error
                return Json(GetDefaultDocumentTypes());
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/required-documents/validate-custom")]
        public IActionResult ValidateCustomDocument([FromBody] CustomDocumentValidationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.DocumentName))
                    return Json(new { success = false, message = "Document name cannot be empty." });

                // Check for special characters/symbols (only allow letters, numbers, spaces, and hyphens)
                if (!Regex.IsMatch(request.DocumentName, @"^[a-zA-Z0-9\s\-\/\(\)]+$"))
                    return Json(new { success = false, message = "Only letters, numbers, spaces, hyphens, slashes, and parentheses are allowed." });

                // Trim and check length
                var trimmedDoc = request.DocumentName.Trim();
                if (trimmedDoc.Length < 3)
                    return Json(new { success = false, message = "Document name must be at least 3 characters long." });

                if (trimmedDoc.Length > 200)
                    return Json(new { success = false, message = "Document name must not exceed 200 characters." });

                // Check if document already exists in database (case-insensitive)
                var trimmedDocLower = trimmedDoc.ToLower();
                var existingDoc = _documentTypeRepo.Table
                    .FirstOrDefault(x => x.DisplayName.ToLower() == trimmedDocLower);

                if (existingDoc != null)
                    return Json(new { success = false, message = "This document type already exists." });

                return Json(new { success = true, documentName = trimmedDoc });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateCustomDocument: {ex.Message}");
                return Json(new { success = false, message = "Validation failed. Please try again." });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/required-documents/add-custom")]
        public async Task<IActionResult> AddCustomDocument([FromBody] AddCustomDocumentRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (customer == null || await _customerService.IsGuestAsync(customer))
                    return Json(new { success = false, message = "You must be logged in to add custom documents." });

                if (string.IsNullOrWhiteSpace(request?.DocumentName))
                    return Json(new { success = false, message = "Document name cannot be empty." });

                // Validate again on the server
                if (!Regex.IsMatch(request.DocumentName, @"^[a-zA-Z0-9\s\-\/\(\)]+$"))
                    return Json(new { success = false, message = "Invalid characters in document name." });

                var trimmedDoc = request.DocumentName.Trim();
                var trimmedDocLower = trimmedDoc.ToLower();
                var trimmedDocKey = trimmedDocLower.Replace(' ', '-').Replace('/', '-').Replace("(", "").Replace(")", "");

                // Check if document already exists in database (both system-defined and custom)
                var existingDocType = _documentTypeRepo.Table
                    .FirstOrDefault(x => x.DisplayName.ToLower() == trimmedDocLower ||
                                         x.DocumentKey.ToLower() == trimmedDocKey);

                if (existingDocType != null)
                {
                    return Json(new { success = false, message = "This document type already exists." });
                }

                // Create new custom document type in database
                var now = DateTime.UtcNow;
                var maxDisplayOrder = _documentTypeRepo.Table
                    .Where(x => x.CreatedByCustomerId == customer.Id || x.IsSystemDefined)
                    .Max(x => (int?)x.DisplayOrder) ?? 0;

                var newDocType = new RequiredDocumentType
                {
                    DocumentKey = trimmedDocKey,
                    DisplayName = trimmedDoc,
                    Description = request.Description,
                    IsActive = true,
                    IsSystemDefined = false,
                    DisplayOrder = maxDisplayOrder + 1,
                    Category = request.Category ?? "Custom",
                    IsCommonlyRequired = request.IsCommonlyRequired,
                    CreatedOnUtc = now,
                    UpdatedOnUtc = now,
                    CreatedByCustomerId = customer.Id
                };

                await _documentTypeRepo.InsertAsync(newDocType);

                Console.WriteLine($"Successfully added custom document: {trimmedDoc} (Key: {newDocType.DocumentKey})");

                return Json(new { 
                    success = true, 
                    documentKey = newDocType.DocumentKey, 
                    documentName = trimmedDoc, 
                    message = "Custom document added successfully." 
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddCustomDocument: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Failed to add custom document: {ex.Message}" });
            }
        }
    }
}
