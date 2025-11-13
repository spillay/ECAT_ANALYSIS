using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Web.Framework.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq;

namespace Nop.Plugin.SITA.Core.Components
{
    /// <summary>
    /// Selected preferential goals view component - displays selected goals in read-only format
    /// </summary>
    public partial class SelectedPreferentialGoalsViewComponent : NopViewComponent
    {
        #region Fields

        private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalsRepository;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;

        #endregion

        #region Ctor

        public SelectedPreferentialGoalsViewComponent(
            IRepository<SitaRFQPreferentialGoals> preferentialGoalsRepository,
            IWorkContext workContext,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService)
        {
            _preferentialGoalsRepository = preferentialGoalsRepository;
            _workContext = workContext;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke the view component
        /// </summary>
        /// <returns>View component result</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Try to get draft preferential goals using the same mechanism as the JavaScript
            // First, check if there's a draft key in localStorage (we'll get this from customer attributes)
            var draftKeyValue = await _genericAttributeService.GetAttributeAsync<string>(customer, "PreferentialGoalsDraftKey");

            List<SitaRFQPreferentialGoals> preferentialGoals = new();

            // Strategy 1: Try draftKey if available
            if (!string.IsNullOrEmpty(draftKeyValue) && Guid.TryParse(draftKeyValue, out var draftKey))
            {
                preferentialGoals = await _preferentialGoalsRepository.Table
                    .Where(pg => pg.DraftKey == draftKey && pg.IsDraft)
                    .OrderBy(pg => pg.Id)
                    .ToListAsync();
            }

            // Strategy 2: If no draft key or no goals found, get by customer ID (for logged-in customers)
            if (!preferentialGoals.Any() && !await _customerService.IsGuestAsync(customer))
            {
                preferentialGoals = await _preferentialGoalsRepository.Table
                    .Where(pg => pg.CreatedByCustomerId == customer.Id && pg.IsDraft)
                    .OrderBy(pg => pg.Id)
                    .ToListAsync();
            }

            // Format the selected goals for display
            if (preferentialGoals.Any())
            {
                var formattedGoals = FormatSelectedPreferentialGoals(preferentialGoals);
                return View(null, formattedGoals);
            }

            return View(null, string.Empty);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Format selected preferential goals for display
        /// </summary>
        /// <param name="goals">List of selected preferential goals</param>
        /// <returns>Formatted HTML string</returns>
        private static string FormatSelectedPreferentialGoals(IList<SitaRFQPreferentialGoals> goals)
        {
            if (!goals?.Any() == true)
                return string.Empty;

            // Goal display names mapping
            var goalDisplayNames = new Dictionary<string, string>
            {
                ["local-products-rsa"] = "Local products-RSA",
                ["local-products-list-regions"] = "Local products-list of regions-(other option)",
                ["enterprise-specific-provinces"] = "Enterprise in specific provinces",
                ["enterprise-specific-regions"] = "Enterprise in specific regions (list of regions)-other option",
                ["hdi-smme-youth"] = "HDI (Historically disadvantaged individuals), SMME and Youth",
                ["new-jobs-labor-absorption"] = "New jobs/intensification of labor absorption",
                ["eme-qse-black-owned"] = "EME (Exempted Micro Enterprise) or QSE (Qualifying Small Enterprise) which is at least 51% owned by black people",
                ["eme-qse-black-youth"] = "EME or QSE which is at least 51% owned by black youth",
                ["eme-qse-black-women"] = "EME or QSE which is at least 51% owned by black women",
                ["eme-qse-black-disability"] = "EME or QSE which is at least 51% owned by black people with disability",
                ["eme-qse-black-other"] = "EME or QSE which is at least 51% owned by black people (other categories)",
                ["other-goal"] = "Other Goal"
            };

            var totalPoints = goals.Sum(g => g.Points);

            var formattedLines = new List<string>
            {
                "<div class=\"selected-preferential-goals-header\">",
                $"<strong>Preferential Goals ({goals.Count} selected, {totalPoints} total points):</strong>",
                "</div>",
                "<div class=\"selected-preferential-goals-list\">"
            };

            foreach (var goal in goals)
            {
                var displayName = goalDisplayNames.GetValueOrDefault(goal.PreferentialGoal, goal.PreferentialGoal);
                var percentage = !string.IsNullOrEmpty(goal.Percentage) ? $" ({goal.Percentage})" : "";
                var points = goal.Points > 0 ? $" - {goal.Points} points" : "";
                var requiredDocs = !string.IsNullOrEmpty(goal.RequiredDocuments) ?
                    $"<br/><small class=\"required-docs\">Required docs: {goal.RequiredDocuments}</small>" : "";

                formattedLines.Add($"<div class=\"preferential-goal-item\">");
                formattedLines.Add($"<span class=\"goal-name\">{displayName}{percentage}{points}</span>");
                if (!string.IsNullOrEmpty(requiredDocs))
                    formattedLines.Add(requiredDocs);
                formattedLines.Add("</div>");
            }

            formattedLines.Add("</div>");

            return string.Join("\n", formattedLines);
        }

        #endregion
    }
}