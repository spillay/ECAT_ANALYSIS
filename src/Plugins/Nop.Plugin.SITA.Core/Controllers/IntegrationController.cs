using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Framework.Controllers;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;

namespace Nop.Plugin.SITA.Core.Controllers
{
    /// <summary>
    /// Controller for testing external system integrations
    /// </summary>
    [AutoValidateAntiforgeryToken]
    public class IntegrationController : Controller
    {
        private readonly ICsdIntegrationService _csdIntegrationService;

        public IntegrationController(ICsdIntegrationService csdIntegrationService)
        {
            _csdIntegrationService = csdIntegrationService;
        }

        /// <summary>
        /// Test CSD supplier verification with MAAA0586980
        /// </summary>
        [HttpGet]
        [IgnoreAntiforgeryToken]
        [Route("plugins/sita.core/integration/verify-supplier")]
        public async Task<IActionResult> VerifySupplier()
        {
            try
            {
                // Test with the specified MAAA number
                const string testMaaaNumber = "MAAA0586980";

                var result = await _csdIntegrationService.VerifySupplierIsRegisteredAsync(testMaaaNumber);

                return Json(new
                {
                    success = true,
                    maaaNumber = testMaaaNumber,
                    isRegistered = result,
                    message = result ? "Supplier is registered in CSD" : "Supplier not found in CSD",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message,
                    message = "Error occurred while verifying supplier in CSD",
                    timestamp = DateTime.UtcNow
                });
            }
        }
    }
}
