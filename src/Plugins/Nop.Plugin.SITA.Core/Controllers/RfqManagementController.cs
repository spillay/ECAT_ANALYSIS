
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Helpers;
using Nop.Plugin.SITA.Core.Services;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.SITA.Core.Controllers
{
    /// <summary>
    /// Controller for managing RFQ Save/Edit operations WITHOUT separate draft entity
    /// Uses existing SitaRFQ entity with Saved/Edited status and OrderId=0 for unsaved RFQs
    /// </summary>
    [AutoValidateAntiforgeryToken]
    public class RfqManagementController : BasePluginController
    {
        #region Fields

        private readonly IRfqService _rfqService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly ICustomerService _customerService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ILogger _logger;
        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalsRepo;

        #endregion

        #region Ctor

        public RfqManagementController(
            IRfqService rfqService,
            IWorkContext workContext,
            IStoreContext storeContext,
            ICustomerService customerService,
            IStateProvinceService stateProvinceService,
            IShoppingCartService shoppingCartService,
            ILogger logger,
            IRepository<SitaRFQ> rfqRepository,
            IRepository<SitaRFQPreferentialGoals> preferentialGoalsRepo)
        {
            _rfqService = rfqService;
            _workContext = workContext;
            _storeContext = storeContext;
            _customerService = customerService;
            _stateProvinceService = stateProvinceService;
            _shoppingCartService = shoppingCartService;
            _logger = logger;
            _rfqRepository = rfqRepository;
            _preferentialGoalsRepo = preferentialGoalsRepo;
        }

        #endregion
        /*
        #region Methods

        /// <summary>
        /// Save RFQ without publishing - creates SitaRFQ with Saved status, OrderId = 0
        /// This allows buyers to save their RFQ before deciding to publish
        /// </summary>
        /// <param name="form">Form collection containing checkout/RFQ data</param>
        /// <returns>JSON result with success status and RFQ information</returns>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> SaveRfq(IFormCollection form)
        {
            try
            {
                // FIRST LOG - Check if we even reach this endpoint
                await _logger.InformationAsync("========================================");
                await _logger.InformationAsync("RFQ Management: SaveRfq endpoint HIT!");
                await _logger.InformationAsync("========================================");
                
                var customer = await _workContext.GetCurrentCustomerAsync();
                var store = await _storeContext.GetCurrentStoreAsync();

                if (customer == null)
                {
                    await _logger.ErrorAsync("RFQ Management: Customer is NULL!");
                    return Json(new
                    {
                        success = false,
                        message = "Customer session not found. Please refresh the page and try again."
                    });
                }

                await _logger.InformationAsync($"RFQ Management: Customer ID = {customer.Id}, Email = {customer.Email}");
                await _logger.InformationAsync($"RFQ Management: Form Keys Count = {form.Keys.Count}");
                
                // Check if customer already has an active saved/edited RFQ
                var existingRfq = _rfqRepository.Table
                    .Where(r => r.CreatedBy == customer.Id &&
                                r.IsActive &&
                                (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) &&
                                r.OrderId == 0)
                    .OrderByDescending(r => r.CreatedOnUtc)
                    .FirstOrDefault();

                // Extract data from form - handle both named and numbered checkout attributes
                // The form uses numbered attributes like checkout_attribute_2, checkout_attribute_3, etc.
                var formKeys = form.Keys.Where(k => k.StartsWith("checkout_attribute_")).ToList();
                
                await _logger.InformationAsync($"RFQ Management: Received {formKeys.Count} checkout attributes");
                foreach (var key in formKeys)
                {
                    await _logger.InformationAsync($"RFQ Management: {key} = {form[key]}");
                }
                
                // Extract checkout attributes (numbered format)
                // Based on actual form structure:
                // checkout_attribute_2 = Province (dropdown - stores value ID)
                // checkout_attribute_3 = RFQ Description (textarea)
                // checkout_attribute_4 = Approved Budget (text input)
                // checkout_attribute_6 = Briefing Session (radio - value 7 or 8)
                // checkout_attribute_9 = Validity Period (dropdown - stores value ID) 
                // checkout_attribute_11 = Special Conditions (textarea)
                
                var rfqDescription = form.Keys.Any(k => k.Contains("3")) ? form["checkout_attribute_3"].FirstOrDefault() : null;
                var approvedBudgetString = form.Keys.Any(k => k.Contains("4")) ? form["checkout_attribute_4"].FirstOrDefault() : null;
                var validityPeriodValueId = form.Keys.Any(k => k.Contains("9")) ? form["checkout_attribute_9"].FirstOrDefault() : null;
                var provinceValueId = form.Keys.Any(k => k.Contains("2")) ? form["checkout_attribute_2"].FirstOrDefault() : null;
                var briefingSessionValueId = form.Keys.Any(k => k.Contains("6")) ? form["checkout_attribute_6"].FirstOrDefault() : null;
                var specialConditions = form.Keys.Any(k => k.Contains("11")) ? form["checkout_attribute_11"].FirstOrDefault() : null;
                
                await _logger.InformationAsync($"RFQ Management: Extracted - Description: {rfqDescription}, Budget: {approvedBudgetString}, ValidityValueId: {validityPeriodValueId}");
                
                // Handle date fields (they come as _day, _month, _year)
                var publicationDay = form.Keys.Any(k => k.Contains("7_day")) ? form["checkout_attribute_7_day"].FirstOrDefault() : null;
                var publicationMonth = form.Keys.Any(k => k.Contains("7_month")) ? form["checkout_attribute_7_month"].FirstOrDefault() : null;
                var publicationYear = form.Keys.Any(k => k.Contains("7_year")) ? form["checkout_attribute_7_year"].FirstOrDefault() : null;
                
                var closingDay = form.Keys.Any(k => k.Contains("8_day")) ? form["checkout_attribute_8_day"].FirstOrDefault() : null;
                var closingMonth = form.Keys.Any(k => k.Contains("8_month")) ? form["checkout_attribute_8_month"].FirstOrDefault() : null;
                var closingYear = form.Keys.Any(k => k.Contains("8_year")) ? form["checkout_attribute_8_year"].FirstOrDefault() : null;
                
                var briefingDay = form.Keys.Any(k => k.Contains("10_day")) ? form["checkout_attribute_10_day"].FirstOrDefault() : null;
                var briefingMonth = form.Keys.Any(k => k.Contains("10_month")) ? form["checkout_attribute_10_month"].FirstOrDefault() : null;
                var briefingYear = form.Keys.Any(k => k.Contains("10_year")) ? form["checkout_attribute_10_year"].FirstOrDefault() : null;

                
                // Parse dates from day/month/year components
                DateTime? publicationDateTime = null;
                if (!string.IsNullOrEmpty(publicationYear) && !string.IsNullOrEmpty(publicationMonth) && !string.IsNullOrEmpty(publicationDay))
                {
                    if (DateTime.TryParse($"{publicationYear}-{publicationMonth}-{publicationDay}", out var pubDate))
                    {
                        publicationDateTime = pubDate;
                    }
                }

                DateTime? closingDateTime = null;
                if (!string.IsNullOrEmpty(closingYear) && !string.IsNullOrEmpty(closingMonth) && !string.IsNullOrEmpty(closingDay))
                {
                    if (DateTime.TryParse($"{closingYear}-{closingMonth}-{closingDay}", out var closeDate))
                    {
                        closingDateTime = closeDate;
                    }
                }

                DateTime? briefingDateTime = null;
                if (!string.IsNullOrEmpty(briefingYear) && !string.IsNullOrEmpty(briefingMonth) && !string.IsNullOrEmpty(briefingDay))
                {
                    if (DateTime.TryParse($"{briefingYear}-{briefingMonth}-{briefingDay}", out var briefDate))
                    {
                        briefingDateTime = briefDate;
                    }
                }

                var approvedBudget = RFQUtils.ParseCheckoutAttributeDecimal(approvedBudgetString, 0);
                
                // For dropdowns, the form sends the selected VALUE ID, not the text
                // We need to convert these value IDs to actual values
                // For now, store the value ID as-is and handle conversion on retrieval
                var validityPeriod = int.TryParse(validityPeriodValueId, out var vp) ? vp : 30;
                
                // Briefing session: value 7 = Yes, value 8 = No (assumption based on form data)
                var isBriefingNeeded = briefingSessionValueId == "7";

                // Get province ID from the value ID
                int provinceId = int.TryParse(provinceValueId, out var pId) ? pId : 0;

                // Determine scoring model
                var scoringModel = approvedBudget >= 50000000 ? ScoringModel.Model9010 : ScoringModel.Model8020;

                await _logger.InformationAsync($"RFQ Management: Parsed data - Description: {rfqDescription}, Budget: {approvedBudget}, Province: {provinceId}, Validity: {validityPeriod}");

                if (existingRfq != null)
                {
                    // Update existing saved RFQ
                    existingRfq.Title = !string.IsNullOrWhiteSpace(rfqDescription) ? rfqDescription : "Saved RFQ";
                    existingRfq.Description = rfqDescription;
                    existingRfq.Department = customer.Company;
                    existingRfq.PublicationDateUtc = publicationDateTime;
                    existingRfq.ClosingDateUtc = closingDateTime;
                    //existingRfq.BriefingSessionRequired = isBriefingNeeded;
                    //existingRfq.BriefingDateUtc = briefingDateTime;
                    existingRfq.ValidityPeriod = validityPeriod;
                    existingRfq.ApprovedBudget = approvedBudget;
                    existingRfq.ProvinceId = provinceId;
                    existingRfq.ScoringModel = scoringModel;
                    existingRfq.StatusId = (int)RfqStatus.Saved;
                    existingRfq.PublishedOnUtc = null;

                    await _rfqService.UpdateRfqAsync(existingRfq);

                    // Link any draft preferential goals to this RFQ (important for updates)
                    await LinkPreferentialGoalsToRfq(existingRfq.Id, customer.Id);

                    await _logger.InformationAsync($"RFQ Management: Updated saved RFQ {existingRfq.Id} for customer {customer.Id}");

                    return Json(new
                    {
                        success = true,
                        message = "RFQ saved successfully. You can logout and resume later.",
                        rfqId = existingRfq.Id,
                        rfqNumber = existingRfq.RfqNumber,
                        isNew = false
                    });
                }
                else
                {
                    // Create new RFQ with Saved status and NO OrderId
                    var rfq = new SitaRFQ
                    {
                        RfqNumber = $"RFQ-DRAFT-{DateTime.UtcNow.Ticks}",
                        Title = !string.IsNullOrWhiteSpace(rfqDescription) ? rfqDescription : "Saved RFQ",
                        Description = rfqDescription,
                        Department = customer.Company ?? "N/A",
                        StatusId = (int)RfqStatus.Saved,
                        CreatedOnUtc = DateTime.UtcNow,
                        PublicationDateUtc = publicationDateTime,
                        ClosingDateUtc = closingDateTime,
                        //IsBriefingSessionNeeded = isBriefingNeeded,
                        //BriefingDateUtc = briefingDateTime,
                        ScoringModel = scoringModel,
                        ValidityPeriod = validityPeriod,
                        CreatedBy = customer.Id,
                        OrderId = 0, // NO ORDER YET
                        IsActive = true,
                        ApprovedBudget = approvedBudget,
                        ProvinceId = provinceId,
                        PublishedOnUtc = null
                    };

                    await _rfqService.InsertRfqAsync(rfq);

                    // Update RFQ number to include actual ID
                    rfq.RfqNumber = $"RFQ-DRAFT-{rfq.Id}";
                    await _rfqService.UpdateRfqAsync(rfq);

                    // Link any draft preferential goals
                    await LinkPreferentialGoalsToRfq(rfq.Id, customer.Id);

                    await _logger.InformationAsync($"RFQ Management: Created new saved RFQ {rfq.Id} for customer {customer.Id}");

                    return Json(new
                    {
                        success = true,
                        message = "RFQ saved successfully. You can logout and resume later.",
                        rfqId = rfq.Id,
                        rfqNumber = rfq.RfqNumber,
                        isNew = true
                    });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("========================================");
                await _logger.ErrorAsync($"RFQ Management: EXCEPTION in SaveRfq!");
                await _logger.ErrorAsync($"Error Message: {ex.Message}");
                await _logger.ErrorAsync($"Stack Trace: {ex.StackTrace}");
                await _logger.ErrorAsync($"Inner Exception: {ex.InnerException?.Message}");
                await _logger.ErrorAsync("========================================");
                
                return Json(new
                {
                    success = false,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get active saved RFQ for current customer to prepopulate form
        /// Returns RFQ in readonly mode until Edit button is clicked
        /// </summary>
        /// <returns>JSON with RFQ data</returns>
        [HttpGet]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> GetSavedRfq()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer == null || await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = true, hasSavedRfq = false, message = "Not logged in" });
                }

                // Find active saved/edited RFQ without order
                var savedRfq = _rfqRepository.Table
                    .Where(r => r.CreatedBy == customer.Id &&
                                r.IsActive &&
                                (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) &&
                                r.OrderId == 0)
                    .OrderByDescending(r => r.CreatedOnUtc)
                    .FirstOrDefault();

                if (savedRfq == null)
                {
                    return Json(new { success = true, hasSavedRfq = false });
                }

                // Get preferential goals associated with this RFQ
                var preferentialGoals = _preferentialGoalsRepo.Table
                    .Where(pg => pg.RfqId == savedRfq.Id && !pg.IsDraft)
                    .Select(pg => new
                    {
                        id = pg.Id,
                        preferentialGoal = pg.PreferentialGoal,
                        percentage = pg.Percentage,
                        points = pg.Points,
                        requiredDocuments = pg.RequiredDocuments,
                        draftKey = pg.DraftKey
                    })
                    .ToList();

                await _logger.InformationAsync($"RFQ Management: Found {preferentialGoals.Count} preferential goals for RFQ {savedRfq.Id}");

                // Return data in numbered checkout attribute format to match form
                return Json(new
                {
                    success = true,
                    hasSavedRfq = true,
                    rfq = new
                    {
                        id = savedRfq.Id,
                        rfqNumber = savedRfq.RfqNumber,
                        // Numbered attribute format matching ACTUAL form fields:
                        // checkout_attribute_2 = Province dropdown (value ID)
                        // checkout_attribute_3 = RFQ Description textarea
                        // checkout_attribute_4 = Approved Budget text input
                        // checkout_attribute_6 = Briefing Session radio (7=Yes, 8=No)
                        // checkout_attribute_9 = Validity Period dropdown (value ID)
                        // checkout_attribute_11 = Special Conditions textarea
                        
                        checkout_attribute_3 = savedRfq.Description, // RFQ Description
                        checkout_attribute_4 = savedRfq.ApprovedBudget.ToString(), // Approved budget
                        checkout_attribute_9 = savedRfq.ValidityPeriod.ToString(), // Validity period (as value ID)
                        checkout_attribute_2 = savedRfq.ProvinceId.ToString(), // Province (as value ID)
                        //checkout_attribute_6 = savedRfq.IsBriefingSessionNeeded ? "7" : "8", // Briefing session (7=Yes, 8=No)
                        checkout_attribute_11 = savedRfq.Description, // Special Conditions (same as description for now)
                        // Date components - publication (7)
                        checkout_attribute_7_day = savedRfq.PublicationDateUtc?.Day.ToString(),
                        checkout_attribute_7_month = savedRfq.PublicationDateUtc?.Month.ToString(),
                        checkout_attribute_7_year = savedRfq.PublicationDateUtc?.Year.ToString(),
                        // Date components - closing (8)
                        checkout_attribute_8_day = savedRfq.ClosingDateUtc?.Day.ToString(),
                        checkout_attribute_8_month = savedRfq.ClosingDateUtc?.Month.ToString(),
                        checkout_attribute_8_year = savedRfq.ClosingDateUtc?.Year.ToString(),
                        // Date components - briefing (10)
                        //checkout_attribute_10_day = savedRfq.BriefingDateUtc?.Day.ToString(),
                        //checkout_attribute_10_month = savedRfq.BriefingDateUtc?.Month.ToString(),
                        //checkout_attribute_10_year = savedRfq.BriefingDateUtc?.Year.ToString(),
                        // Legacy fields for compatibility
                        status = savedRfq.Status.ToString(),
                        createdOn = savedRfq.CreatedOnUtc
                    },
                    // Include preferential goals for prepopulation
                    preferentialGoals = preferentialGoals
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"RFQ Management: Error retrieving saved RFQ: {ex.Message}", ex);
                return Json(new { success = false, message = "Error retrieving saved RFQ" });
            }
        }

        /// <summary>
        /// Edit saved RFQ - updates the RFQ and changes status to Edited
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="form">Updated form data</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> EditRfq(int rfqId, IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer == null)
                {
                    return Json(new { success = false, message = "Customer not found" });
                }

                var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
                if (rfq == null)
                {
                    return Json(new { success = false, message = "RFQ not found" });
                }

                // Verify ownership
                if (rfq.CreatedBy != customer.Id)
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Only allow editing if status is Saved or Edited (not Published)
                if (rfq.StatusId != (int)RfqStatus.Saved && rfq.StatusId != (int)RfqStatus.Edited)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Cannot edit RFQ in {rfq.Status} status. Only saved RFQs can be edited."
                    });
                }

                // Extract numbered checkout attributes (same mapping as SaveRfq)
                await _logger.InformationAsync($"RFQ Management: EditRfq called for RFQ {rfqId}");
                
                var formKeys = form.Keys.Where(k => k.StartsWith("checkout_attribute_")).ToList();
                await _logger.InformationAsync($"RFQ Management: Received {formKeys.Count} checkout attributes for edit");
                
                var rfqDescription = form.Keys.Any(k => k.Contains("3")) ? form["checkout_attribute_3"].FirstOrDefault() : null;
                var approvedBudgetString = form.Keys.Any(k => k.Contains("4")) ? form["checkout_attribute_4"].FirstOrDefault() : null;
                var validityPeriodValueId = form.Keys.Any(k => k.Contains("9")) ? form["checkout_attribute_9"].FirstOrDefault() : null;
                var provinceValueId = form.Keys.Any(k => k.Contains("2")) ? form["checkout_attribute_2"].FirstOrDefault() : null;
                var briefingSessionValueId = form.Keys.Any(k => k.Contains("6")) ? form["checkout_attribute_6"].FirstOrDefault() : null;
                var specialConditions = form.Keys.Any(k => k.Contains("11")) ? form["checkout_attribute_11"].FirstOrDefault() : null;
                
                // Handle date fields (they come as _day, _month, _year)
                var publicationDay = form.Keys.Any(k => k.Contains("7_day")) ? form["checkout_attribute_7_day"].FirstOrDefault() : null;
                var publicationMonth = form.Keys.Any(k => k.Contains("7_month")) ? form["checkout_attribute_7_month"].FirstOrDefault() : null;
                var publicationYear = form.Keys.Any(k => k.Contains("7_year")) ? form["checkout_attribute_7_year"].FirstOrDefault() : null;
                
                var closingDay = form.Keys.Any(k => k.Contains("8_day")) ? form["checkout_attribute_8_day"].FirstOrDefault() : null;
                var closingMonth = form.Keys.Any(k => k.Contains("8_month")) ? form["checkout_attribute_8_month"].FirstOrDefault() : null;
                var closingYear = form.Keys.Any(k => k.Contains("8_year")) ? form["checkout_attribute_8_year"].FirstOrDefault() : null;
                
                var briefingDay = form.Keys.Any(k => k.Contains("10_day")) ? form["checkout_attribute_10_day"].FirstOrDefault() : null;
                var briefingMonth = form.Keys.Any(k => k.Contains("10_month")) ? form["checkout_attribute_10_month"].FirstOrDefault() : null;
                var briefingYear = form.Keys.Any(k => k.Contains("10_year")) ? form["checkout_attribute_10_year"].FirstOrDefault() : null;
                
                // Parse dates from day/month/year components
                DateTime? publicationDateTime = null;
                if (!string.IsNullOrEmpty(publicationYear) && !string.IsNullOrEmpty(publicationMonth) && !string.IsNullOrEmpty(publicationDay))
                {
                    if (DateTime.TryParse($"{publicationYear}-{publicationMonth}-{publicationDay}", out var pubDate))
                    {
                        publicationDateTime = pubDate;
                    }
                }

                DateTime? closingDateTime = null;
                if (!string.IsNullOrEmpty(closingYear) && !string.IsNullOrEmpty(closingMonth) && !string.IsNullOrEmpty(closingDay))
                {
                    if (DateTime.TryParse($"{closingYear}-{closingMonth}-{closingDay}", out var closeDate))
                    {
                        closingDateTime = closeDate;
                    }
                }

                DateTime? briefingDateTime = null;
                if (!string.IsNullOrEmpty(briefingYear) && !string.IsNullOrEmpty(briefingMonth) && !string.IsNullOrEmpty(briefingDay))
                {
                    if (DateTime.TryParse($"{briefingYear}-{briefingMonth}-{briefingDay}", out var briefDate))
                    {
                        briefingDateTime = briefDate;
                    }
                }

                var approvedBudget = RFQUtils.ParseCheckoutAttributeDecimal(approvedBudgetString, 0);
                var validityPeriod = int.TryParse(validityPeriodValueId, out var vp) ? vp : 30;
                var isBriefingNeeded = briefingSessionValueId == "7";
                int provinceId = int.TryParse(provinceValueId, out var pId) ? pId : 0;
                var scoringModel = approvedBudget >= 50000000 ? ScoringModel.Model9010 : ScoringModel.Model8020;

                // Update RFQ fields
                rfq.Title = !string.IsNullOrWhiteSpace(rfqDescription) ? rfqDescription : rfq.Title;
                rfq.Description = rfqDescription;
                rfq.PublicationDateUtc = publicationDateTime;
                rfq.ClosingDateUtc = closingDateTime;
                rfq.IsBriefingSessionNeeded = isBriefingNeeded;
                rfq.BriefingDateUtc = briefingDateTime;
                rfq.ValidityPeriod = validityPeriod;
                rfq.ApprovedBudget = approvedBudget;
                rfq.ProvinceId = provinceId;
                rfq.ScoringModel = scoringModel;
                rfq.StatusId = (int)RfqStatus.Edited;

                await _rfqService.UpdateRfqAsync(rfq);

                await _logger.InformationAsync($"RFQ Management: Successfully edited RFQ {rfqId} by customer {customer.Id}");

                return Json(new
                {
                    success = true,
                    message = "RFQ updated successfully. Your changes have been saved.",
                    rfqId = rfq.Id,
                    rfqNumber = rfq.RfqNumber,
                    isNew = false
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("========================================");
                await _logger.ErrorAsync($"RFQ Management: EXCEPTION in EditRfq!");
                await _logger.ErrorAsync($"RFQ ID: {rfqId}");
                await _logger.ErrorAsync($"Error Message: {ex.Message}");
                await _logger.ErrorAsync($"Stack Trace: {ex.StackTrace}");
                await _logger.ErrorAsync($"Inner Exception: {ex.InnerException?.Message}");
                await _logger.ErrorAsync("========================================");
                
                return Json(new { success = false, message = $"Error updating RFQ: {ex.Message}" });
            }
        }

        /// <summary>
        /// Delete saved RFQ
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> DeleteRfq(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var rfq = await _rfqService.GetRfqByIdAsync(rfqId);

                if (rfq == null)
                {
                    return Json(new { success = false, message = "RFQ not found" });
                }

                if (rfq.CreatedBy != customer.Id)
                {
                    return Json(new { success = false, message = "Unauthorized" });
                }

                // Only allow deleting saved/edited RFQs (not published)
                if (rfq.StatusId != (int)RfqStatus.Saved && rfq.StatusId != (int)RfqStatus.Edited)
                {
                    return Json(new { success = false, message = "Cannot delete published RFQ" });
                }

                await _rfqService.DeleteRfqAsync(rfq);

                return Json(new { success = true, message = "RFQ deleted successfully" });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"RFQ Management: Error deleting RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "Error deleting RFQ" });
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets province ID by name
        /// </summary>
        private async Task<int> GetProvinceIdByName(string provinceName)
        {
            if (string.IsNullOrWhiteSpace(provinceName))
                return 0;

            try
            {
                var stateProvinces = await _stateProvinceService.GetStateProvincesAsync(showHidden: false);
                var provinceEntity = stateProvinces.FirstOrDefault(p =>
                    p.Name.Equals(provinceName, StringComparison.OrdinalIgnoreCase));

                return provinceEntity?.Id ?? 0;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"RFQ Management: Error retrieving province '{provinceName}': {ex.Message}", ex);
                return 0;
            }
        }

        /// <summary>
        /// Links draft preferential goals to RFQ
        /// </summary>
        private async Task LinkPreferentialGoalsToRfq(int rfqId, int customerId)
        {
            var draftGoals = _preferentialGoalsRepo.Table
                .Where(pg => pg.CreatedByCustomerId == customerId && pg.IsDraft)
                .ToList();

            if (draftGoals.Any())
            {
                foreach (var goal in draftGoals)
                {
                    goal.RfqId = rfqId;
                    goal.IsDraft = false;
                    await _preferentialGoalsRepo.UpdateAsync(goal);
                }

                await _logger.InformationAsync($"RFQ Management: Linked {draftGoals.Count} preferential goals to RFQ {rfqId}");
            }
        }

        #endregion
        */
    }
}
