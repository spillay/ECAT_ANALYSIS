using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.SITA.ItsmIntegration.Controllers
{
    [Route("api/itsm")]
    [ApiController]
    public class ItsmIntegrationController : BaseController
    {
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { status = "success", message = "ITSM Plugin API is working." });
        }
    }
}
