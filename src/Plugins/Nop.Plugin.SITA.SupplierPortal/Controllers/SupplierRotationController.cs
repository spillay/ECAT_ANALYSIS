using Microsoft.AspNetCore.Mvc;
using Nop.Core.Events;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.SITA.SupplierPortal.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class SupplierRotationController : BasePluginController
    {
        private readonly IEventPublisher _eventPublisher;

        public SupplierRotationController(IEventPublisher eventPublisher)
        {
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public IActionResult OnPublish(int provinceId, int inviteCount)
        {
            // Publish event that can be handled by other components
            _eventPublisher.Publish(new SupplierRotationPublishedEvent
            {
                ProvinceId = provinceId,
                InviteCount = inviteCount,
                PublishedDateUtc = DateTime.UtcNow
            });

            return Json(new { success = true, message = "Supplier rotation data processed successfully" });
        }
    }

    public class SupplierRotationPublishedEvent
    {
        public int ProvinceId { get; set; }
        public int InviteCount { get; set; }
        public DateTime PublishedDateUtc { get; set; }
    }
}