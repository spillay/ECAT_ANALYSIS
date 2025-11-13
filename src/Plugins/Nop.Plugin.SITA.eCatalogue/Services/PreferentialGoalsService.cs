using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Services.Common;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.ECatalogue.Services
{
    /// <summary>
    /// Service for managing preferential goals with JSON serialization
    /// </summary>
    public class PreferentialGoalsService : IPreferentialGoalsService
    {
        private const string PREFERENTIAL_GOALS_KEY = "PreferentialGoalsJson";

        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IRepository<PreferentialGoalType> _goalTypeRepo;
        private readonly ICustomerService _customerService;
        private readonly IRepository<RequiredDocumentType> _documentTypeRepo;
        private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalsRepo;

        public PreferentialGoalsService(
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            IStoreContext storeContext,
            IRepository<PreferentialGoalType> goalTypeRepo,
            ICustomerService customerService,
            IRepository<RequiredDocumentType> documentTypeRepo,
            IRepository<SitaRFQPreferentialGoals> preferentialGoalsRepo
            )
        {
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _storeContext = storeContext;
            _goalTypeRepo = goalTypeRepo;
            _customerService = customerService;
            _documentTypeRepo = documentTypeRepo;
            _preferentialGoalsRepo = preferentialGoalsRepo;
        }
        #region Utilities
        /// <summary>
        /// Gets all available goal types from database (both system-defined and custom)
        /// </summary>
        public async Task<Dictionary<string, string>> GetGoalDisplayNamesAsync()
        {
            var goalTypes = new Dictionary<string, string>();

            try
            {
                // Try to get system-defined goal types from database
                var systemGoalTypes = _goalTypeRepo.Table
                    .Where(x => x.IsActive && x.IsSystemDefined)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => new { x.GoalKey, x.DisplayName })
                    .ToList();

                // Add system-defined goals to the dictionary
                foreach (var goalType in systemGoalTypes)
                {
                    goalTypes[goalType.GoalKey] = goalType.DisplayName;
                }

                Console.WriteLine($"Loaded {goalTypes.Count} system goals from database");

                // If no goals were loaded from database, use fallback
                if (goalTypes.Count == 0)
                {
                    Console.WriteLine("No goals found in database, using fallback goals");
                    goalTypes = GetDefaultGoalTypes();
                }
            }
            catch (Exception ex)
            {
                // Log the exception and fall back to hardcoded goal types
                Console.WriteLine($"Database error in GetGoalDisplayNamesAsync: {ex.Message}");
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                goalTypes = GetDefaultGoalTypes();
                Console.WriteLine($"Using fallback goals: {goalTypes.Count} items");
            }

            // Get custom goal types from database if customer is registered
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer != null && !await _customerService.IsGuestAsync(customer))
                {
                    // Get custom goal types for this customer from database
                    var customGoalTypes = _goalTypeRepo.Table
                        .Where(x => x.IsActive && !x.IsSystemDefined && x.CreatedByCustomerId == customer.Id)
                        .OrderBy(x => x.DisplayOrder)
                        .Select(x => new { x.GoalKey, x.DisplayName })
                        .ToList();

                    foreach (var goalType in customGoalTypes)
                    {
                        goalTypes[goalType.GoalKey] = goalType.DisplayName;
                    }

                    Console.WriteLine($"Loaded {customGoalTypes.Count} custom goals from database for customer {customer.Id}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading custom goals or customer context: {ex.Message}");
            }

            return goalTypes;
        }


        public async Task<List<SitaRFQPreferentialGoals>> GetAllPreferentialGoalsAsync(int id)
        {
            // Get preferential goals associated with this RFQ 
            var preferentialGoals = await Task.Run(() =>
                _preferentialGoalsRepo.Table.Where(pg => pg.RfqId == id && !pg.IsDraft)
                    .OrderBy(pg => pg.Id)
                    .Select(pg => new SitaRFQPreferentialGoals
                    {
                        RfqId = id,
                        PreferentialGoal = pg.PreferentialGoal,
                        Percentage = pg.Percentage,
                        Points = pg.Points,
                        OrderId = pg.OrderId,
                        IsDraft = pg.IsDraft,
                        CreatedByCustomerId = pg.CreatedByCustomerId,
                        RequiredDocuments = pg.RequiredDocuments,
                        DraftKey = pg.DraftKey,
                        CreatedOnUtc = pg.CreatedOnUtc
                    })
                    .ToList()
            );

            return preferentialGoals;
        }

        #endregion


        /// <summary>
        /// Gets all available document types from database (both system-defined and custom)
        /// </summary>
        public async Task<List<string>> GetDocumentDisplayNamesAsync()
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

        /// <summary>
        /// Serialize PreferentialGoalsModel to JSON string
        /// </summary>
        public string SerializeToJson(PreferentialGoalsModel model)
        {
            if (model == null)
                return string.Empty;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };

            return JsonSerializer.Serialize(model, options);
        }

        /// <summary>
        /// Deserialize JSON string to PreferentialGoalsModel
        /// </summary>
        public PreferentialGoalsModel DeserializeFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new PreferentialGoalsModel();

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<PreferentialGoalsModel>(json, options) ?? new PreferentialGoalsModel();
            }
            catch (JsonException)
            {
                return new PreferentialGoalsModel();
            }
        }

        /// <summary>
        /// Save preferential goals as JSON to generic attribute
        /// </summary>
        public async Task SavePreferentialGoalsAsync(PreferentialGoalsModel model)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            // Serialize model to JSON
            var jsonValue = SerializeToJson(model);

            // Save to generic attribute
            await _genericAttributeService.SaveAttributeAsync(
               customer,
                  PREFERENTIAL_GOALS_KEY,
                          jsonValue,
                   store.Id);
        }

        /// <summary>
        /// Load preferential goals from generic attribute
        /// </summary>
        public async Task<PreferentialGoalsModel> LoadPreferentialGoalsAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            // Load from generic attribute
            var jsonValue = await _genericAttributeService.GetAttributeAsync<string>(
                       customer,
                       PREFERENTIAL_GOALS_KEY,
                       store.Id);

            if (string.IsNullOrWhiteSpace(jsonValue))
                return new PreferentialGoalsModel();

            return DeserializeFromJson(jsonValue);
        }

        /// <summary>
        /// Validate preferential goals
        /// </summary>
        public (bool IsValid, string ErrorMessage) ValidatePreferentialGoals(PreferentialGoalsModel model)
        {
            if (model == null || model.Rows == null || !model.Rows.Any())
                return (false, "At least one preferential goal is required");

            var totalPoints = model.Rows.Sum(r => r.Points);
            if (totalPoints > model.MaxTotalPoints)
                return (false, $"Total points ({totalPoints}) exceeds maximum allowed ({model.MaxTotalPoints})");

            foreach (var row in model.Rows)
            {
                if (string.IsNullOrWhiteSpace(row.Goal))
                    return (false, "Goal name is required for all rows");

                if (row.Percentage < 0 || row.Percentage > 100)
                    return (false, "Percentage must be between 0 and 100");

                if (row.Points < 0)
                    return (false, "Points cannot be negative");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Clear saved preferential goals
        /// </summary>
        public async Task ClearPreferentialGoalsAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            await _genericAttributeService.SaveAttributeAsync<string>(
                customer,
                PREFERENTIAL_GOALS_KEY,
                null,
                store.Id);
        }
        #region Fallbacks
        private static Dictionary<string, string> GetDefaultGoalTypes()
        {
            return new Dictionary<string, string>
            {
                { "local-products-rsa", "Local products-RSA" },
                { "local-products-list-regions", "Local products-list of regions-(other option)" },
                { "enterprise-specific-provinces", "Enterprise in specific provinces" },
                { "enterprise-specific-regions", "Enterprise in specific regions (list of regions)-other option" },
                { "hdi-smme-youth", "HDI (Historically disadvantaged individuals), SMME and Youth" },
                { "new-jobs-labor-absorption", "New jobs/intensification of labor absorption" },
                { "eme-qse-black-owned", "EME (Exempted Micro Enterprise) or QSE (Qualifying Small Enterprise) which is at least 51% owned by black people" },
                { "eme-qse-black-youth", "EME or QSE which is at least 51% owned by black youth" },
                { "eme-qse-black-women", "EME or QSE which is at least 51% owned by black women" },
                { "eme-qse-black-disability", "EME or QSE which is at least 51% owned by black people with disability" },
                { "eme-qse-black-other", "EME or QSE which is at least 51% owned by black people (other categories)" },
                { "other-goal", "Other Goal" }
            };
        }

        Task<Dictionary<string, string>> IPreferentialGoalsService.GetGoalDisplayNamesAsync()
        {
            return GetGoalDisplayNamesAsync();
        }

      
        #endregion
    }
}
