using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Plugin.SITA.ECatalogue.Services;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.SITA.ECatalogue.Controllers
{
    public class PreferentialGoalsController : BasePluginController
    {
        private readonly IPreferentialGoalsService _preferentialGoalsService;

        public PreferentialGoalsController(IPreferentialGoalsService preferentialGoalsService)
        {
            _preferentialGoalsService = preferentialGoalsService;
        }


        /*

        /// <summary>
        /// Save preferential goals from AJAX request
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SavePreferentialGoals([FromBody] PreferentialGoalsModel model)
        {
            try
            {
                // Simple save without strict validation (allow partial saves)
                await _preferentialGoalsService.SavePreferentialGoalsAsync(model);

                return Json(new { success = true, message = "Preferential goals saved successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Load preferential goals via AJAX
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> LoadPreferentialGoals()
        {
            try
            {
                var model = await _preferentialGoalsService.LoadPreferentialGoalsAsync();

                return Json(new
                {
                    success = true,
                    data = model
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Clear all preferential goals
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ClearPreferentialGoals()
        {
            try
            {
                await _preferentialGoalsService.ClearPreferentialGoalsAsync();

                return Json(new { success = true, message = "Preferential goals cleared successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        */
    }
}
