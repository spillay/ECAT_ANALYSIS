using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Data;
using Nop.Services.Customers;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Models;
using Nop.Services.Common;
using System.Text.RegularExpressions;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.Core.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class PreferentialGoalsController : Controller
    {
        private readonly IRepository<SitaRFQPreferentialGoals> _repo;
        private readonly IRepository<PreferentialGoalType> _goalTypeRepo;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILogger _logger;

        public PreferentialGoalsController(
            IRepository<SitaRFQPreferentialGoals> repo,
            IRepository<PreferentialGoalType> goalTypeRepo,
            IWorkContext workContext,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILogger logger
            )
        {
            _repo = repo;
            _goalTypeRepo = goalTypeRepo;
            _workContext = workContext;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _logger = logger;
        }

        /// <summary>
        /// Gets all available goal types from database (both system-defined and custom)
        /// </summary>
        private async Task<Dictionary<string, string>> GetGoalDisplayNamesAsync()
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

        /// <summary>
        /// Gets the default hardcoded goal types as fallback when database table doesn't exist
        /// </summary>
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

        [HttpGet]
        [Route("plugins/sita.core/preferential-goals/available")]
        public async Task<IActionResult> GetAvailableGoals()
        {
            try
            {
                var allGoals = await GetGoalDisplayNamesAsync();
                Console.WriteLine($"GetAvailableGoals returning {allGoals.Count} goals");
                return Json(allGoals);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAvailableGoals: {ex.Message}");
                // Return fallback goals even if there's an error
                return Json(GetDefaultGoalTypes());
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/preferential-goals/validate-custom")]
        public IActionResult ValidateCustomGoal([FromBody] CustomGoalValidationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.GoalName))
                    return Json(new { success = false, message = "Goal name cannot be empty." });

                // Check for special characters/symbols (only allow letters, numbers, spaces, and hyphens)
                if (!Regex.IsMatch(request.GoalName, @"^[a-zA-Z0-9\s\-]+$"))
                    return Json(new { success = false, message = "Special characters/symbols are not allowed. Please use only letters, numbers, spaces, and hyphens." });

                // Trim and check length
                var trimmedGoal = request.GoalName.Trim();
                if (trimmedGoal.Length < 3)
                    return Json(new { success = false, message = "Goal name must be at least 3 characters long." });

                if (trimmedGoal.Length > 200)
                    return Json(new { success = false, message = "Goal name must not exceed 200 characters." });

                return Json(new { success = true, goalName = trimmedGoal });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateCustomGoal: {ex.Message}");
                return Json(new { success = false, message = "Validation failed. Please try again." });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/preferential-goals/add-custom")]
        public async Task<IActionResult> AddCustomGoal([FromBody] AddCustomGoalRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (customer == null || await _customerService.IsGuestAsync(customer))
                    return Json(new { success = false, message = "You must be logged in to add custom goals." });

                if (string.IsNullOrWhiteSpace(request?.GoalName))
                    return Json(new { success = false, message = "Goal name cannot be empty." });

                // Validate again on the server
                if (!Regex.IsMatch(request.GoalName, @"^[a-zA-Z0-9\s\-]+$"))
                    return Json(new { success = false, message = "Special characters/symbols are not allowed." });

                var trimmedGoal = request.GoalName.Trim();
                var trimmedGoalLower = trimmedGoal.ToLower();
                var trimmedGoalKey = trimmedGoalLower.Replace(' ', '-');

                // Check if goal already exists in database (both system-defined and custom)
                // Use ToLower() for case-insensitive comparison that can be translated to SQL
                var existingGoalType = _goalTypeRepo.Table
                    .FirstOrDefault(x => x.DisplayName.ToLower() == trimmedGoalLower ||
                                         x.GoalKey.ToLower() == trimmedGoalKey);

                if (existingGoalType != null)
                {
                    return Json(new { success = false, message = "This goal already exists." });
                }

                // Create new custom goal type in database
                var now = DateTime.UtcNow;
                var maxDisplayOrder = _goalTypeRepo.Table
                    .Where(x => x.CreatedByCustomerId == customer.Id || x.IsSystemDefined)
                    .Max(x => (int?)x.DisplayOrder) ?? 0;

                var newGoalType = new PreferentialGoalType
                {
                    GoalKey = trimmedGoal.ToLowerInvariant().Replace(' ', '-'),
                    DisplayName = trimmedGoal,
                    Description = null,
                    IsActive = true,
                    IsSystemDefined = false,
                    DisplayOrder = maxDisplayOrder + 1,
                    CreatedOnUtc = now,
                    UpdatedOnUtc = now,
                    CreatedByCustomerId = customer.Id
                };

                await _goalTypeRepo.InsertAsync(newGoalType);

                Console.WriteLine($"Successfully added custom goal: {trimmedGoal} (Key: {newGoalType.GoalKey})");

                return Json(new { success = true, goalKey = newGoalType.GoalKey, goalName = trimmedGoal, message = "Custom goal added successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddCustomGoal: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Failed to add custom goal: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("plugins/sita.core/preferential-goals/drafts")]
        public async Task<IActionResult> GetDrafts(Guid? draftKey = null)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var query = _repo.Table.Where(x => x.IsDraft);
                if (draftKey.HasValue)
                    query = query.Where(x => x.DraftKey == draftKey.Value);
                else if (customer != null && !await _customerService.IsGuestAsync(customer))
                    query = query.Where(x => x.CreatedByCustomerId == customer.Id);

                var goalDisplayNames = await GetGoalDisplayNamesAsync();
                var list = query.OrderBy(x => x.Id).Select(x => new PreferentialGoalDto(
                    x.Id,
                    x.RfqId,
                    x.PreferentialGoal,
                    goalDisplayNames.GetValueOrDefault(x.PreferentialGoal, x.PreferentialGoal), // Add display name
                    x.Percentage,
                    x.Points,
                    x.DraftKey,
                    x.RequiredDocuments
                )).ToList();
                return Json(list);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDrafts: {ex.Message}");
                // Return empty list if database error
                return Json(new List<PreferentialGoalDto>());
            }
        }

        [HttpGet]
        [Route("plugins/sita.core/preferential-goals/rfq/{rfqId:int}")]
        public async Task<IActionResult> GetRfqGoals(int rfqId)
        {
             // Get finalized (non-draft) preferential goals for a specific RFQ
            var query = _repo.Table.Where(x => x.RfqId == rfqId && !x.IsDraft);
            var goalDisplayNames = await GetGoalDisplayNamesAsync();
            var list = query.OrderBy(x => x.Id).Select(x => new PreferentialGoalDto(
                x.Id,
                x.RfqId,
                x.PreferentialGoal,
                goalDisplayNames.GetValueOrDefault(x.PreferentialGoal, x.PreferentialGoal), // Add display name
                x.Percentage,
                x.Points,
                x.DraftKey,
                x.RequiredDocuments
            )).ToList();
            return Json(list);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/preferential-goals")]
        public async Task<IActionResult> CreateOrUpdate([FromBody] PreferentialGoalDto dto)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var now = DateTime.UtcNow;

                if (dto == null)
                    return BadRequest("Invalid goal data.");
                
                // Allow empty PreferentialGoal for draft creation (user hasn't selected yet)
                string goalToSave = dto.PreferentialGoal?.Trim() ?? "";

                // Only validate and process goal type if a goal is specified
                if (!string.IsNullOrEmpty(goalToSave))
                {
                    var goalToSaveLower = goalToSave.ToLower();
                    var goalToSaveKey = goalToSaveLower.Replace(' ', '-');
                    
                    // Check if this is a new custom goal that needs to be added to PreferentialGoalTypes first
                    // Use ToLower() for case-insensitive comparison that can be translated to SQL
                    var existingGoalType = _goalTypeRepo.Table
                        .FirstOrDefault(x => x.GoalKey.ToLower() == goalToSaveKey ||
                                             x.DisplayName.ToLower() == goalToSaveLower);

                    if (existingGoalType == null)
                    {
                        // This is a new custom goal - create it in PreferentialGoalTypes first
                        var maxDisplayOrder = _goalTypeRepo.Table
                            .Max(x => (int?)x.DisplayOrder) ?? 0;

                        var newGoalType = new PreferentialGoalType
                        {
                            GoalKey = goalToSave.ToLowerInvariant().Replace(' ', '-'),
                            DisplayName = goalToSave,
                            Description = "Custom goal created via RFQ",
                            IsActive = true,
                            IsSystemDefined = false,
                            DisplayOrder = maxDisplayOrder + 1,
                            CreatedOnUtc = now,
                            UpdatedOnUtc = now,
                            CreatedByCustomerId = customer?.Id
                        };

                        await _goalTypeRepo.InsertAsync(newGoalType);
                        Console.WriteLine($"Created new goal type in preferentialgoaltype: {goalToSave}");

                        // Update goalToSave to use the proper GoalKey for consistency
                        goalToSave = newGoalType.GoalKey;
                    }
                    else
                    {
                        // Use the existing goal's key for consistency
                        goalToSave = existingGoalType.GoalKey;
                    }
                }

                SitaRFQPreferentialGoals entity;
                if (dto.Id.HasValue && dto.Id.Value > 0)
                {
                    entity = await _repo.GetByIdAsync(dto.Id.Value);
                    if (entity == null)
                        return NotFound();

                    // update
                    entity.PreferentialGoal = goalToSave;
                    entity.Percentage = dto.Percentage;
                    entity.Points = (int)Math.Round(dto.Points);
                    entity.DraftKey = dto.DraftKey;
                    entity.RequiredDocuments = dto.RequiredDocuments;
                    await _repo.UpdateAsync(entity);
                    if (dto.DraftKey.HasValue && customer != null && !await _customerService.IsGuestAsync(customer))
                        await _genericAttributeService.SaveAttributeAsync(customer, "PreferentialGoalsDraftKey", dto.DraftKey.Value.ToString());
                    return Json(new { success = true, id = entity.Id });
                }

                // new entry
                entity = new SitaRFQPreferentialGoals
                {
                    RfqId = dto.RfqId == 0 ? 1 : dto.RfqId,
                    PreferentialGoal = goalToSave,
                    Percentage = dto.Percentage,
                    Points = (int)Math.Round(dto.Points),
                    OrderId = 1,
                    IsDraft = true,
                    DraftKey = dto.DraftKey ?? Guid.NewGuid(),
                    RequiredDocuments = dto.RequiredDocuments,
                    CreatedByCustomerId = customer?.Id,
                    CreatedOnUtc = now
                };

                await _repo.InsertAsync(entity);
                if (customer != null && !await _customerService.IsGuestAsync(customer))
                    await _genericAttributeService.SaveAttributeAsync(customer, "PreferentialGoalsDraftKey", entity.DraftKey.ToString());
                return Json(new { success = true, id = entity.Id, draftKey = entity.DraftKey });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateOrUpdate: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Failed to save: {ex.Message}" });
            }
        }

        [HttpDelete]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/preferential-goals/all/{draftKey:guid}")]
        public async Task<IActionResult> DeleteAllAsync(Guid? draftKey = null)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var query = _repo.Table.Where(x => x.IsDraft);
                if (draftKey.HasValue)
                    query = query.Where(x => x.DraftKey == draftKey.Value);
                else if (customer != null && !await _customerService.IsGuestAsync(customer))
                    query = query.Where(x => x.CreatedByCustomerId == customer.Id);

                
                var list = query.Select(x => x.Id ).ToList();
                list.ForEach(async i => await Delete(i)); 
                _logger.Information($"Deleting {list.Count()} draft preferential goals for customer {customer?.Id} with draftKey {draftKey}");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
               
                _logger.Error($"Error in Delete All Drafts: {ex.Message}");
                // Return empty list if database error
                return Json(new List<PreferentialGoalDto>());
            }
            
        }

        [HttpDelete]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/preferential-goals/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            await _repo.DeleteAsync(entity);
            return Json(new { success = true });
        }

        /// <summary>
        /// Test endpoint to check database table status
        /// </summary>
        [HttpGet]
        [Route("plugins/sita.core/preferential-goals/test-db")]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                
                var count = _goalTypeRepo.Table.Count();
                var systemGoals = _goalTypeRepo.Table
                    .Where(x => x.IsActive && x.IsSystemDefined)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => new { x.Id, x.GoalKey, x.DisplayName, x.IsActive, x.IsSystemDefined, x.DisplayOrder })
                    .ToList();

                var customGoalsFromDb = _goalTypeRepo.Table
                    .Where(x => x.IsActive && !x.IsSystemDefined)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => new { x.Id, x.GoalKey, x.DisplayName, x.CreatedByCustomerId, x.DisplayOrder })
                    .ToList();

                // Check legacy custom goals from generic attributes
                string legacyCustomGoals = null;
                List<string> legacyGoalsList = new List<string>();
                if (customer != null && !await _customerService.IsGuestAsync(customer))
                {
                    legacyCustomGoals = await _genericAttributeService.GetAttributeAsync<string>(customer, "CustomPreferentialGoals");
                    if (!string.IsNullOrWhiteSpace(legacyCustomGoals))
                    {
                        legacyGoalsList = legacyCustomGoals.Split(new[] { "|||" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    }
                }

                var goalDisplayNames = await GetGoalDisplayNamesAsync();

                return Json(new 
                { 
                    success = true, 
                    message = "Database table accessible",
                    customerId = customer?.Id,
                    totalRecords = count,
                    systemGoalsCount = systemGoals.Count,
                    systemGoals = systemGoals,
                    customGoalsFromDbCount = customGoalsFromDb.Count,
                    customGoalsFromDb = customGoalsFromDb,
                    legacyCustomGoalsRaw = legacyCustomGoals,
                    legacyCustomGoalsList = legacyGoalsList,
                    legacyCustomGoalsCount = legacyGoalsList.Count,
                    processedGoalNames = goalDisplayNames,
                    fallbackGoalsCount = GetDefaultGoalTypes().Count
                });
            }
            catch (Exception ex)
            {
                return Json(new 
                { 
                    success = false, 
                    message = "Database error: " + ex.Message,
                    exceptionType = ex.GetType().Name,
                    stackTrace = ex.StackTrace?.Split('\n')?.Take(5),
                    fallbackGoals = GetDefaultGoalTypes()
                });
            }
        }

        /// <summary>
        /// Initialize default preferential goals in the database
        /// </summary>
        [HttpPost]
        [Route("plugins/sita.core/preferential-goals/initialize")]
        public async Task<IActionResult> InitializeDefaultGoals()
        {
            try
            {
                // Check if system goals already exist
                var existingSystemGoals = _goalTypeRepo.Table
                    .Where(x => x.IsSystemDefined)
                    .Count();

                if (existingSystemGoals > 0)
                {
                    return Json(new { success = true, message = $"Default goals already initialized ({existingSystemGoals} goals found)." });
                }

                // Insert default goals
                var defaultGoals = GetDefaultGoalTypes();
                var now = DateTime.UtcNow;
                var displayOrder = 1;

                foreach (var goal in defaultGoals)
                {
                    var newGoalType = new PreferentialGoalType
                    {
                        GoalKey = goal.Key,
                        DisplayName = goal.Value,
                        Description = null,
                        IsActive = true,
                        IsSystemDefined = true,
                        DisplayOrder = displayOrder++,
                        CreatedOnUtc = now,
                        UpdatedOnUtc = now,
                        CreatedByCustomerId = null
                    };

                    await _goalTypeRepo.InsertAsync(newGoalType);
                }

                return Json(new { success = true, message = $"Successfully initialized {defaultGoals.Count} default goals." });
            }
            catch (Exception ex)
            {
                return Json(new 
                { 
                    success = false, 
                    message = "Initialization failed: " + ex.Message,
                    exceptionType = ex.GetType().Name
                });
            }
        }

        /// <summary>
        /// Migrate legacy custom goals from generic attributes to database table
        /// </summary>
        [HttpPost]
        [Route("plugins/sita.core/preferential-goals/migrate-legacy")]
        public async Task<IActionResult> MigrateLegacyCustomGoals()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                
                if (customer == null || await _customerService.IsGuestAsync(customer))
                    return Json(new { success = false, message = "You must be logged in to migrate goals." });

                // Get legacy custom goals from generic attributes
                var legacyCustomGoals = await _genericAttributeService.GetAttributeAsync<string>(customer, "CustomPreferentialGoals");
                if (string.IsNullOrWhiteSpace(legacyCustomGoals))
                {
                    return Json(new { success = true, message = "No legacy custom goals found to migrate.", migratedCount = 0 });
                }

                var legacyGoalsList = legacyCustomGoals.Split(new[] { "|||" }, StringSplitOptions.RemoveEmptyEntries);
                var migratedCount = 0;
                var errors = new List<string>();
                var now = DateTime.UtcNow;

                // Get the current max display order
                var maxDisplayOrder = _goalTypeRepo.Table
                    .Where(x => x.CreatedByCustomerId == customer.Id || x.IsSystemDefined)
                    .Max(x => (int?)x.DisplayOrder) ?? 0;

                foreach (var legacyGoal in legacyGoalsList)
                {
                    var trimmedGoal = legacyGoal.Trim();
                    if (string.IsNullOrEmpty(trimmedGoal)) continue;

                    try
                    {
                        var trimmedGoalLower = trimmedGoal.ToLower();
                        var trimmedGoalKey = trimmedGoalLower.Replace(' ', '-').Replace("_", "-");
                        
                        // Check if this goal already exists in the database
                        // Use ToLower() for case-insensitive comparison that can be translated to SQL
                        var existingGoal = _goalTypeRepo.Table
                            .FirstOrDefault(x => x.DisplayName.ToLower() == trimmedGoalLower ||
                                                 x.GoalKey.ToLower() == trimmedGoalKey);

                        if (existingGoal == null)
                        {
                            // Create new goal type in database
                            var newGoalType = new PreferentialGoalType
                            {
                                GoalKey = trimmedGoalKey,
                                DisplayName = trimmedGoal,
                                Description = "Migrated from legacy storage",
                                IsActive = true,
                                IsSystemDefined = false,
                                DisplayOrder = ++maxDisplayOrder,
                                CreatedOnUtc = now,
                                UpdatedOnUtc = now,
                                CreatedByCustomerId = customer.Id
                            };

                            await _goalTypeRepo.InsertAsync(newGoalType);
                            migratedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Failed to migrate '{trimmedGoal}': {ex.Message}");
                    }
                }

                // Optionally clear the legacy storage after successful migration
                if (migratedCount > 0 && errors.Count == 0)
                {
                    await _genericAttributeService.SaveAttributeAsync<string>(customer, "CustomPreferentialGoals", null);
                }

                return Json(new 
                { 
                    success = true, 
                    message = $"Migration completed. {migratedCount} goals migrated.",
                    migratedCount = migratedCount,
                    errors = errors,
                    legacyStorageCleared = migratedCount > 0 && errors.Count == 0
                });
            }
            catch (Exception ex)
            {
                return Json(new 
                { 
                    success = false, 
                    message = "Migration failed: " + ex.Message,
                    exceptionType = ex.GetType().Name
                });
            }
        }

    }
}