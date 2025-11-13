using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Models.Disclosure;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Controllers
{
    /// <summary>
    /// Controller for testing RFQ questionnaire functionality
    /// Provides test endpoints for questionnaire operations, question management, and response generation
    /// </summary>
    [HttpsRequirement]
    [AutoValidateAntiforgeryToken]
    public class QuestionnaireTestController : BasePublicController
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IRFQQuestionnaireService _rfqQuestionnaireService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISupplierService _supplierService;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public QuestionnaireTestController(
            ICustomerService customerService,
            IRFQQuestionnaireService rfqQuestionnaireService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISupplierService supplierService,
            IWorkContext workContext)
        {
            _customerService = customerService;
            _rfqQuestionnaireService = rfqQuestionnaireService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _supplierService = supplierService;
            _workContext = workContext;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Test endpoint to retrieve all RFQ disclosure questionnaire questions
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetDisclosureQuestions(bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get disclosure questionnaire by type
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync(QuestionnaireTypes.RFQDisclosure);
                var questionnaire = questionnaires.FirstOrDefault();

                if (questionnaire == null)
                {
                    return Json(new { success = false, message = "No disclosure questionnaire found. Please run the SQL script to create disclosure questions first." });
                }

                // Get questions for the questionnaire
                var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        questionnaire = new
                        {
                            id = questionnaire.Id,
                            name = questionnaire.Name,
                            description = questionnaire.Description,
                            type = questionnaire.QuestionnaireType,
                            version = questionnaire.Version,
                            isActive = questionnaire.IsActive
                        },
                        questions = questions.Select(q => new
                        {
                            id = q.Id,
                            questionKey = q.QuestionKey,
                            questionText = q.QuestionText,
                            questionType = q.QuestionType,
                            category = q.Category,
                            isRequired = q.IsRequired,
                            displayOrder = q.DisplayOrder,
                            helpText = q.HelpText,
                            options = q.Options?.Select(o => new
                            {
                                id = o.Id,
                                value = o.OptionValue,
                                text = o.OptionText,
                                displayOrder = o.DisplayOrder
                            })
                        })
                    },
                    message = $"Retrieved questionnaire '{questionnaire.Name}' with {questions.Count} questions"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get all questionnaire types
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetAllQuestionnaires(bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get all questionnaires
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync(null, null);

                return Json(new
                {
                    success = true,
                    data = questionnaires.Select(q => new
                    {
                        id = q.Id,
                        name = q.Name,
                        description = q.Description,
                        type = q.QuestionnaireType,
                        version = q.Version,
                        isActive = q.IsActive,
                        isTemplate = q.IsTemplate,
                        displayOrder = q.DisplayOrder,
                        createdOnUtc = q.CreatedOnUtc,
                        updatedOnUtc = q.UpdatedOnUtc,
                        categoryTags = q.CategoryTags,
                        instructions = q.Instructions
                    }),
                    message = $"Retrieved {questionnaires.Count} questionnaires"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get questions by category
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionsByCategory(string category = "Compliance", bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get disclosure questionnaire
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync(QuestionnaireTypes.RFQDisclosure);
                var questionnaire = questionnaires.FirstOrDefault();

                if (questionnaire == null)
                {
                    return Json(new { success = false, message = "No disclosure questionnaire found." });
                }

                // Get questions by category
                var allQuestions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id);
                var categoryQuestions = allQuestions.Where(q =>
                    string.Equals(q.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        category = category,
                        totalQuestions = categoryQuestions.Count,
                        questions = categoryQuestions.Select(q => new
                        {
                            id = q.Id,
                            questionKey = q.QuestionKey,
                            questionText = q.QuestionText,
                            questionType = q.QuestionType,
                            isRequired = q.IsRequired,
                            displayOrder = q.DisplayOrder,
                            helpText = q.HelpText,
                            validationRules = q.ValidationRules,
                            optionsCount = q.Options?.Count ?? 0
                        })
                    },
                    message = $"Found {categoryQuestions.Count} questions in category '{category}'"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to simulate creating question responses
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> CreateTestResponses([FromBody] CreateTestResponsesRequest request, bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get disclosure questionnaire
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync(QuestionnaireTypes.RFQDisclosure);
                var questionnaire = questionnaires.FirstOrDefault();

                if (questionnaire == null)
                {
                    return Json(new { success = false, message = "No disclosure questionnaire found." });
                }

                // Create sample responses
                var responses = new List<RFQQuestionResponse>();
                var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id);

                foreach (var question in questions.Take(request?.MaxResponses ?? 5))
                {
                    var response = new RFQQuestionResponse
                    {
                        RFQQuestionnaireId = question.RFQQuestionnaireId,
                        RFQQuestionId = question.Id,
                        RespondedByCustomerId = customer.Id,
                        ContextType = QuestionnaireContextTypes.RFQSubmission,
                        ContextId = request?.RFQId ?? 1,
                        ResponseValue = GenerateTestResponse(question),
                        RespondedOnUtc = DateTime.UtcNow
                    };

                    responses.Add(response);
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        questionnaireId = questionnaire.Id,
                        questionnaireName = questionnaire.Name,
                        totalResponses = responses.Count,
                        responses = responses.Select(r => new
                        {
                            questionId = r.RFQQuestionId,
                            responseValue = r.ResponseValue,
                            contextType = r.ContextType,
                            contextId = r.ContextId
                        })
                    },
                    message = $"Generated {responses.Count} test responses"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test page to display disclosure form functionality
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> TestDisclosureForms()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // Create a simple test model
            var model = new DisclosureTestModel
            {
                RFQId = 1,
                CustomerId = customer.Id,
                CustomerEmail = customer.Email
            };

            return View("~/Plugins/SITA.SupplierPortal/Views/DisclosureTest/TestDisclosureForms.cshtml", model);
        }

        /// <summary>
        /// Test endpoint to get questions by category
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionCategories(bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get all questions and extract unique categories
                var allQuestions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(1);
                var categories = allQuestions
                    .GroupBy(q => q.Category)
                    .Select(g => new
                    {
                        Category = g.Key,
                        QuestionCount = g.Count(),
                        Questions = g.Select(q => new { q.QuestionKey, q.QuestionText, q.QuestionType }).ToList()
                    })
                    .OrderBy(c => c.Category)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = categories,
                    totalCategories = categories.Count,
                    totalQuestions = allQuestions.Count,
                    message = $"Retrieved {categories.Count} categories with {allQuestions.Count} total questions"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get all questionnaires by type (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionnaires(string questionnaireType = "RFQDisclosure", bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get questionnaires by type
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync(questionnaireType);

                return Json(new
                {
                    success = true,
                    data = questionnaires.Select(q => new
                    {
                        q.Id,
                        q.Name,
                        q.Description,
                        q.QuestionnaireType,
                        q.Version,
                        q.IsActive,
                        q.IsTemplate,
                        q.Instructions,
                        q.CreatedOnUtc,
                        q.UpdatedOnUtc
                    }),
                    message = $"Retrieved {questionnaires.Count} questionnaires for type '{questionnaireType}'"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get questions for a specific questionnaire (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionnaireQuestions(int questionnaireId, string category = null, bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get questions for questionnaire (simplified for basic testing)
                var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaireId);

                var result = new List<object>();
                foreach (var question in questions)
                {
                    var questionData = new
                    {
                        question.Id,
                        question.QuestionKey,
                        question.QuestionText,
                        question.QuestionType,
                        question.Category,
                        question.IsRequired,
                        question.DisplayOrder,
                        question.HelpText,
                        question.MinLength,
                        question.MaxLength,
                        question.MinValue,
                        question.MaxValue,
                        question.AllowMultipleSelection,
                        question.AcceptedFileTypes,
                        question.MaxFileSize,
                        Options = question.QuestionType.ToLower() == "multichoice" ?
                                 question.Options?.Select(o => new { o.Id, o.OptionValue, o.OptionText, o.DisplayOrder }).ToList<object>() :
                                 new List<object>()
                    };
                    result.Add(questionData);
                }

                return Json(new
                {
                    success = true,
                    data = result,
                    message = $"Retrieved {questions.Count} questions for questionnaire {questionnaireId}" +
                             (string.IsNullOrEmpty(category) ? "" : $" in category '{category}'")
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get responses for a specific context (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionnaireResponses(string contextType = "RFQSubmission", int contextId = 1, int? questionnaireId = null, bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get responses for context
                var responses = await _rfqQuestionnaireService.GetResponsesAsync(contextType, contextId, questionnaireId);

                return Json(new
                {
                    success = true,
                    data = responses.Select(r => new
                    {
                        r.Id,
                        r.RFQQuestionnaireId,
                        r.RFQQuestionId,
                        r.ContextType,
                        r.ContextId,
                        r.ResponseValue,
                        r.ResponseText,
                        r.NumericValue,
                        r.DateValue,
                        r.BooleanValue,
                        r.FileDownloadId,
                        r.RespondedOnUtc,
                        r.RespondedByCustomerId,
                        r.Notes
                    }),
                    message = $"Retrieved {responses.Count} responses for {contextType} {contextId}"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to save questionnaire responses (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> SaveQuestionnaireResponses([FromBody] SaveQuestionnaireResponsesModel model)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!model.BypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in" });
                }

                if (model.Responses == null || !model.Responses.Any())
                {
                    return Json(new { success = false, message = "No responses provided" });
                }

                var responses = new List<Domain.RFQQuestionResponse>();
                foreach (var responseData in model.Responses)
                {
                    var response = new Domain.RFQQuestionResponse
                    {
                        RFQQuestionnaireId = model.QuestionnaireId,
                        RFQQuestionId = responseData.QuestionId,
                        ContextType = model.ContextType,
                        ContextId = model.ContextId,
                        ResponseValue = responseData.Value,
                        ResponseText = responseData.Text,
                        Notes = responseData.Notes
                    };

                    // Parse typed values
                    if (decimal.TryParse(responseData.Value, out decimal numericValue))
                        response.NumericValue = numericValue;

                    if (DateTime.TryParse(responseData.Value, out DateTime dateValue))
                        response.DateValue = dateValue;

                    if (bool.TryParse(responseData.Value, out bool boolValue))
                        response.BooleanValue = boolValue;

                    responses.Add(response);
                }

                await _rfqQuestionnaireService.SaveResponsesAsync(responses);

                return Json(new
                {
                    success = true,
                    message = $"Saved {responses.Count} responses for {model.ContextType} {model.ContextId}"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to validate questionnaire responses (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateQuestionnaireResponses([FromBody] ValidateQuestionnaireResponsesModel model)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!model.BypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in" });
                }

                if (model.Responses == null || !model.Responses.Any())
                {
                    return Json(new { success = false, message = "No responses provided for validation" });
                }

                // Validate responses
                var validationResult = await _rfqQuestionnaireService.ValidateResponsesAsync(model.QuestionnaireId, model.Responses);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        validationResult.IsValid,
                        validationResult.Errors,
                        validationResult.Messages
                    },
                    message = validationResult.IsValid ? "All responses are valid" : $"Validation failed with {validationResult.Errors.Count} errors"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to get questionnaire categories (NEW GENERIC SYSTEM)
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionnaireCategories(string questionnaireType = "RFQDisclosure", bool bypassAuth = false)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in (bypass for testing)
                if (!bypassAuth && await _customerService.IsGuestAsync(customer))
                {
                    return Json(new { success = false, message = "User must be logged in. Add ?bypassAuth=true for testing" });
                }

                // Get categories for questionnaire type
                var categories = await _rfqQuestionnaireService.GetQuestionCategoriesAsync(questionnaireType);

                return Json(new
                {
                    success = true,
                    data = categories.Select(c => new { Category = c }),
                    message = $"Retrieved {categories.Count} categories for questionnaire type '{questionnaireType}'"
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Comprehensive test page for RFQ questionnaire system
        /// </summary>
        [HttpGet]
        public virtual IActionResult TestGenericQuestionnaires()
        {
            return View("~/Plugins/SITA.SupplierPortal/Views/DisclosureTest/TestGenericQuestionnaires.cshtml");
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Generates a sample response based on question type
        /// </summary>
        private string GenerateTestResponse(RFQQuestion question)
        {
            switch (question.QuestionType.ToLower())
            {
                case "text":
                    return question.QuestionKey.Contains("NAME") ? "Test Company Ltd" : "Sample text response";

                case "numeric":
                    return question.QuestionKey.Contains("YEARS") ? "5" : question.QuestionKey.Contains("AMOUNT") ? "1000000" : "10";

                case "yesno":
                    return question.IsRequired ? "Yes" : "No";

                case "multichoice":
                    // Return first option if available
                    return question.Options?.FirstOrDefault()?.OptionValue ?? "OPTION_1";

                case "textarea":
                    return "This is a sample multi-line response for testing purposes. It contains detailed information as requested.";

                case "email":
                    return "test@example.com";

                case "phone":
                    return "+1-555-123-4567";

                case "url":
                    return "https://www.example.com";

                case "date":
                    return DateTime.Now.ToString("yyyy-MM-dd");

                case "file":
                    return "sample-document.pdf";

                default:
                    return "Sample response";
            }
        }

        #endregion
    }

    /// <summary>
    /// Simple model for questionnaire testing
    /// </summary>
    public class DisclosureTestModel
    {
        public int RFQId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }
    }

    /// <summary>
    /// Request model for creating test responses
    /// </summary>
    public class CreateTestResponsesRequest
    {
        public int RFQId { get; set; }
        public int MaxResponses { get; set; } = 5;
    }

    /// <summary>
    /// Model for saving questionnaire responses (NEW GENERIC SYSTEM)
    /// </summary>
    public class SaveQuestionnaireResponsesModel
    {
        public int QuestionnaireId { get; set; }
        public string ContextType { get; set; }
        public int ContextId { get; set; }
        public bool BypassAuth { get; set; }
        public List<ResponseDataModel> Responses { get; set; }
    }

    /// <summary>
    /// Model for response data (NEW GENERIC SYSTEM)
    /// </summary>
    public class ResponseDataModel
    {
        public int QuestionId { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>
    /// Model for validating questionnaire responses (NEW GENERIC SYSTEM)
    /// </summary>
    public class ValidateQuestionnaireResponsesModel
    {
        public int QuestionnaireId { get; set; }
        public bool BypassAuth { get; set; }
        public Dictionary<string, string> Responses { get; set; } = new Dictionary<string, string>();
    }
}
