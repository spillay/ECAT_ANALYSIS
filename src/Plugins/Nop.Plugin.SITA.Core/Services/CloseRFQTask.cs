using Microsoft.Extensions.Logging;
using Nop.Core.Events;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Events;
using Nop.Services.ScheduleTasks;
using System.Linq;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Task for closing RFQs that have passed their closing date
    /// </summary>
    public partial class CloseRFQTask : IScheduleTask
    {
        #region Fields

        private readonly ILogger<CloseRFQTask> _logger;
        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IEventPublisher _eventPublisher;

        #endregion

        #region Ctor

        public CloseRFQTask(
            ILogger<CloseRFQTask> logger,
            IRepository<SitaRFQ> rfqRepository,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _rfqRepository = rfqRepository;
            _eventPublisher = eventPublisher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Execute task
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task ExecuteAsync()
        {
            try
            {
                var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

                Console.WriteLine($"[{timestamp}] CloseRFQTask STARTING EXECUTION");
                _logger.LogInformation("CloseRFQTask executed at: {time}", DateTime.UtcNow);

                // Query SitaRFQs with Status = Published (StatusId = 30) and ClosingDate <= current datetime
                var rfqsToClose = _rfqRepository.Table
                    .Where(rfq => rfq.StatusId == (int)RfqStatus.Published &&
                                  rfq.ClosingDateUtc.HasValue &&
                                  rfq.ClosingDateUtc.Value <= DateTime.UtcNow)
                    .ToList();

                Console.WriteLine($"[{timestamp}] Found {rfqsToClose.Count} RFQs ready for closing");
                _logger.LogInformation("Found {count} RFQs ready for closing", rfqsToClose.Count);

                int closedCount = 0;

                foreach (var rfq in rfqsToClose)
                {
                    try
                    {
                        // Update RFQ status to PendingEvaluation
                        rfq.StatusId = (int)RfqStatus.PendingEvaluation;

                        await _rfqRepository.UpdateAsync(rfq);

                        // Publish RFQClosedEvent
                        await _eventPublisher.PublishAsync(new RFQClosedEvent(rfq));

                        closedCount++;

                        Console.WriteLine($"[{timestamp}] Closed RFQ ID: {rfq.Id}, RFQ Number: {rfq.RfqNumber}");
                        _logger.LogInformation("Closed RFQ ID: {rfqId}, RFQ Number: {rfqNumber}", rfq.Id, rfq.RfqNumber);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{timestamp}] ERROR closing RFQ ID: {rfq.Id}, Error: {ex.Message}");
                        _logger.LogError(ex, "Error closing RFQ ID: {rfqId}", rfq.Id);
                    }
                }

                Console.WriteLine($"[{timestamp}] CloseRFQTask completed. Closed {closedCount} RFQs successfully");
                _logger.LogInformation("CloseRFQTask completed. Closed {closedCount} RFQs successfully", closedCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR in CloseRFQTask: {ex.Message}");
                _logger.LogError(ex, "Error occurred during CloseRFQTask execution");
                throw;
            }
        }

        #endregion
    }
}
