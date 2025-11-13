using Microsoft.Extensions.Logging;
using Nop.Core.Events;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Events;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Task for publishing RFQs that are ready for publication
    /// </summary>
    public partial class PublishRFQTask : IScheduleTask
    {
        #region Fields

        private readonly ILogger<PublishRFQTask> _logger;
        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IEventPublisher _eventPublisher;

        #endregion

        #region Ctor

        public PublishRFQTask(
            ILogger<PublishRFQTask> logger,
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

                _logger.LogInformation("PublishRFQTask executed at: {time}", DateTime.UtcNow);

                // Query SitaRFQs with Status = Prepared (StatusId = 20) and PublicationDate >= current datetime
                var rfqsToPublish = _rfqRepository.Table
                    .Where(rfq => rfq.StatusId == (int)RfqStatus.Prepared &&
                                  rfq.PublicationDateUtc.HasValue &&
                                  rfq.PublicationDateUtc.Value <= DateTime.UtcNow &&
                                  rfq.PublishedOnUtc == null) // Only publish if not already published
                    .ToList();

                _logger.LogInformation("Found {count} RFQs ready for publication", rfqsToPublish.Count);

                int publishedCount = 0;

                foreach (var rfq in rfqsToPublish)
                {
                    try
                    {
                        // Update RFQ status to Published and set PublishedOnUtc
                        rfq.StatusId = (int)RfqStatus.Published;
                        rfq.PublishedOnUtc = DateTime.UtcNow;

                        await _rfqRepository.UpdateAsync(rfq);

                        // Publish RFQPublishedEvent
                        await _eventPublisher.PublishAsync(new RFQPublishedEvent(rfq));

                        publishedCount++;

                        _logger.LogInformation("Published RFQ ID: {rfqId}, RFQ Number: {rfqNumber}", rfq.Id, rfq.RfqNumber);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{timestamp}] ERROR publishing RFQ ID: {rfq.Id}, Error: {ex.Message}");
                        _logger.LogError(ex, "Error publishing RFQ ID: {rfqId}", rfq.Id);
                    }
                }

                Console.WriteLine($"[{timestamp}] PublishRFQTask completed. Published {publishedCount} RFQs successfully");
                _logger.LogInformation("PublishRFQTask completed. Published {publishedCount} RFQs successfully", publishedCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR in PublishRFQTask: {ex.Message}");
                _logger.LogError(ex, "Error occurred during PublishRFQTask execution");
                throw;
            }
        }

        #endregion
    }
}
