using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ status service implementation
    /// </summary>
    public partial class RfqStatusService : IRfqStatusService
    {
        #region Fields

        private readonly IRfqService _rfqService;

        #endregion

        #region Ctor

        public RfqStatusService(IRfqService rfqService)
        {
            _rfqService = rfqService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Checks if status change is allowed
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="targetStatus">Target status</param>
        /// <param name="pluginSource">Plugin source requesting the change</param>
        /// <returns>True if status change is allowed</returns>
        public virtual async Task<bool> CanChangeStatusAsync(int rfqId, RfqStatus targetStatus, string pluginSource)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return false;

            var allowedTransitions = await GetAllowedStatusTransitionsAsync(rfq.Status, pluginSource);
            return allowedTransitions.Contains(targetStatus);
        }

        /// <summary>
        /// Changes RFQ status
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="newStatus">New status</param>
        /// <param name="changedBy">User who changed the status</param>
        /// <param name="pluginSource">Plugin source making the change</param>
        public virtual async Task ChangeStatusAsync(int rfqId, RfqStatus newStatus, string changedBy, string pluginSource)
        {
            if (!await CanChangeStatusAsync(rfqId, newStatus, pluginSource))
                throw new InvalidOperationException($"Status change from current status to {newStatus} is not allowed for plugin {pluginSource}");

            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                throw new ArgumentException($"RFQ with ID {rfqId} not found");

            rfq.Status = newStatus;

            // Set published date when status changes to Published
            if (newStatus == RfqStatus.Published && !rfq.PublishedOnUtc.HasValue)
                rfq.PublishedOnUtc = DateTime.UtcNow;

            await _rfqService.UpdateRfqAsync(rfq);
        }

        /// <summary>
        /// Gets allowed status transitions from current status
        /// </summary>
        /// <param name="currentStatus">Current status</param>
        /// <param name="pluginSource">Plugin source requesting transitions</param>
        /// <returns>List of allowed target statuses</returns>
        public virtual async Task<IList<RfqStatus>> GetAllowedStatusTransitionsAsync(RfqStatus currentStatus, string pluginSource)
        {
            var allowedTransitions = new List<RfqStatus>();

            // Define status transition rules based on plugin source and current status
            switch (currentStatus)
            {
                case RfqStatus.Draft:
                    allowedTransitions.AddRange(new[] { RfqStatus.Prepared, RfqStatus.Canceled });
                    break;

                case RfqStatus.Prepared:
                    allowedTransitions.AddRange(new[] { RfqStatus.Published, RfqStatus.Draft, RfqStatus.Canceled });
                    break;

                case RfqStatus.Published:
                    allowedTransitions.AddRange(new[] { RfqStatus.PendingEvaluation, RfqStatus.Canceled, RfqStatus.Closed });
                    break;

                case RfqStatus.PendingEvaluation:
                    if (pluginSource == "SITA.EvaluationPortal")
                        allowedTransitions.Add(RfqStatus.EvaluationInProgress);
                    allowedTransitions.AddRange(new[] { RfqStatus.Canceled, RfqStatus.Closed });
                    break;

                case RfqStatus.EvaluationInProgress:
                    if (pluginSource == "SITA.EvaluationPortal")
                        allowedTransitions.Add(RfqStatus.Evaluated);
                    allowedTransitions.AddRange(new[] { RfqStatus.PendingEvaluation, RfqStatus.Canceled });
                    break;

                case RfqStatus.Evaluated:
                    allowedTransitions.Add(RfqStatus.Closed);
                    if (pluginSource == "SITA.EvaluationPortal")
                        allowedTransitions.Add(RfqStatus.EvaluationInProgress);
                    break;

                case RfqStatus.Canceled:
                    // Generally no transitions from canceled, but could allow reopening in some cases
                    if (pluginSource == "SITA.eCatalogue")
                        allowedTransitions.Add(RfqStatus.Draft);
                    break;

                case RfqStatus.Closed:
                    // Generally final status, but could allow reopening for amendments
                    if (pluginSource == "SITA.eCatalogue")
                        allowedTransitions.Add(RfqStatus.Published);
                    break;
            }

            return await Task.FromResult(allowedTransitions);
        }

        #endregion
    }
}
