using System;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using Nop.Services.Events;
using Nop.Services.Logging;
using Nop.Plugin.SITA.Core.Events;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Data;

namespace Nop.Plugin.SITA.SupplierPortal.Events
{
    /// <summary>
    /// Consumer for RFQ Published events
    /// </summary>
    public class RFQPublishedEventConsumer : IConsumer<RFQPublishedEvent>
    {
        #region Fields

        private readonly ISupplierRotationService _supplierRotationService;
        private readonly IRepository<RFQNotification> _rfqNotificationRepository;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public RFQPublishedEventConsumer(
            ISupplierRotationService supplierRotationService,
            IRepository<RFQNotification> rfqNotificationRepository,
            ILogger logger)
        {
            _supplierRotationService = supplierRotationService;
            _rfqNotificationRepository = rfqNotificationRepository;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Handle the RFQ Published event
        /// </summary>
        /// <param name="eventMessage">Event message</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task HandleEventAsync(RFQPublishedEvent eventMessage)
        {
            if (eventMessage?.RFQ == null)
            {
                _logger.Warning("RFQPublishedEventConsumer: Received null event message or RFQ");
                return;
            }

            try
            {
                await _logger.InformationAsync($"RFQPublishedEventConsumer: Processing RFQ {eventMessage.RFQ.Id} with supplier rotation logic");

                // Use supplier rotation service to determine which suppliers to notify
                var selectedSuppliers = await _supplierRotationService.GetSuppliersForRFQAsync(eventMessage.RFQ);

                if (!selectedSuppliers.Any())
                {
                    await _logger.WarningAsync($"RFQPublishedEventConsumer: No suppliers selected for RFQ {eventMessage.RFQ.Id}");
                    return;
                }

                // Create notification for each selected supplier
                var notificationCount = 0;
                foreach (var supplier in selectedSuppliers)
                {
                    // Check if notification already exists to avoid duplicates
                    var existingNotifications = await _rfqNotificationRepository.GetAllAsync(query =>
                        query.Where(n => n.SupplierId == supplier.Id &&
                                        n.RFQId == eventMessage.RFQ.Id &&
                                        n.NotificationType == "RFQ Sent"));

                    if (existingNotifications.Any())
                        continue; // Skip if notification already exists

                    var notification = new RFQNotification
                    {
                        RFQId = eventMessage.RFQ.Id,
                        SupplierId = supplier.Id, // SupplierId maps to CustomerId for suppliers
                        NotificationType = "RFQ Sent",
                        IsAcknowledged = false,
                        CreatedOnUtc = DateTime.UtcNow
                    };

                    await _rfqNotificationRepository.InsertAsync(notification);
                    notificationCount++;
                }

                await _logger.InformationAsync($"RFQPublishedEventConsumer: Created {notificationCount} notifications for RFQ ID {eventMessage.RFQ.Id}");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"RFQPublishedEventConsumer: Error creating notifications for RFQ ID {eventMessage.RFQ?.Id}", ex);
            }
        }

        #endregion
    }
}
