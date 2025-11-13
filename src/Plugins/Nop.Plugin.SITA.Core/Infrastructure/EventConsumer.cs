using System;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.Core.Infrastructure
{
    /// <summary>
    /// Event consumer for order events
    /// </summary>
    public partial class OrderEventConsumer : IConsumer<OrderPlacedEvent>
    {
        #region Fields

        private readonly IRfqService _rfqService;
        private readonly ILogger _logger;
        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IRepository<SitaRFQPreferentialGoals> _sitaPreferentialGoalsRepo;

        #endregion

        #region Ctor

        public OrderEventConsumer(IRfqService rfqService, ILogger logger, IRepository<SitaRFQ> rfqRepository, IRepository<SitaRFQPreferentialGoals> sitaPreferentialGoalsRepo)
        {
            _rfqService = rfqService;
            _logger = logger;
            _rfqRepository = rfqRepository;
            _sitaPreferentialGoalsRepo = sitaPreferentialGoalsRepo;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Handle order placed event
        /// </summary>
        public async Task HandleEventAsync(OrderPlacedEvent eventMessage)
        {
            await _logger.InformationAsync($"SITA Core: OrderPlacedEvent received for Order ID: {eventMessage?.Order?.Id}");

            if (eventMessage?.Order == null)
                return;

            try
            {
                // Check if customer has an existing saved/edited draft RFQ
                var draftRfq = _rfqRepository.Table
                    .Where(r => r.CreatedBy == eventMessage.Order.CustomerId &&
                                r.IsActive &&
                                (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) &&
                                r.OrderId == 0)
                    .OrderByDescending(r => r.CreatedOnUtc)
                    .FirstOrDefault();

                SitaRFQ sitaRfQ;

                if (draftRfq != null)
                {
                    // Update the existing draft RFQ instead of creating a new one
                    await _logger.InformationAsync($"SITA Core: Found existing draft RFQ {draftRfq.Id} - updating it with Order ID {eventMessage.Order.Id}");
                    
                    draftRfq.OrderId = eventMessage.Order.Id;
                    draftRfq.StatusId = (int)RfqStatus.Prepared; // Change from Saved/Edited to Prepared
                    // Keep the existing RfqNumber - don't update it with order number
                    draftRfq.PublishedOnUtc = DateTime.UtcNow;
                    
                    await _rfqRepository.UpdateAsync(draftRfq);
                    sitaRfQ = draftRfq;
                    
                    await _logger.InformationAsync($"SITA Core: Updated draft RFQ {draftRfq.Id} (RFQ Number: {draftRfq.RfqNumber}) to Prepared status with Order ID {eventMessage.Order.Id}");
                }
                else
                {
                    // No draft found - create a new RFQ from order (original behavior)
                    await _logger.InformationAsync($"SITA Core: No draft RFQ found - creating new RFQ from Order ID {eventMessage.Order.Id}");
                    sitaRfQ = await _rfqService.CreateRfqFromOrderAsync(eventMessage.Order);
                }

                await _logger.InformationAsync($"SITA Core: RFQ {sitaRfQ.Id} finalized for Order ID: {eventMessage.Order.Id}");

                // Get all the Preferential goals created by the customer and associate with the RFQ
                var draftPreferentialGoals = _sitaPreferentialGoalsRepo.Table
                    .Where(pg => pg.CreatedByCustomerId == eventMessage.Order.CustomerId && pg.IsDraft)
                    .ToList();

                if (draftPreferentialGoals.Any())
                {
                    foreach (var pg in draftPreferentialGoals)
                    {
                        pg.RfqId = sitaRfQ.Id; // Link to RFQ
                        pg.IsDraft = false; // Mark as finalized
                        pg.OrderId = eventMessage.Order.Id; // Associate with order

                        // Persist the changes to database
                        await _sitaPreferentialGoalsRepo.UpdateAsync(pg);
                    }

                    await _logger.InformationAsync($"SITA Core: Updated {draftPreferentialGoals.Count} preferential goals for Order ID: {eventMessage.Order.Id}");
                }
                else
                {
                    await _logger.InformationAsync($"SITA Core: No draft preferential goals found for Customer ID: {eventMessage.Order.CustomerId}");
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SITA Core: Error creating RFQ for Order {eventMessage.Order.Id}: {ex.Message}", ex);
            }
        }

        #endregion
    }
}