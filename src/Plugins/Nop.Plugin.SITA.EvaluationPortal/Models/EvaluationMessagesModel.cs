using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents an evaluation messages list model
    /// </summary>
    public partial record EvaluationMessagesModel : BaseNopModel
    {
        public EvaluationMessagesModel()
        {
            Messages = new List<EvaluationMessageModel>();
        }

        /// <summary>
        /// Gets or sets the bid submission identifier
        /// </summary>
        public int BidSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the bid submission reference
        /// </summary>
        public string BidSubmissionReference { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string RfqTitle { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the evaluator name (if viewing as supplier)
        /// </summary>
        public string EvaluatorName { get; set; }

        /// <summary>
        /// Gets or sets the messages
        /// </summary>
        public IList<EvaluationMessageModel> Messages { get; set; }

        /// <summary>
        /// Gets or sets the total message count
        /// </summary>
        public int TotalMessages { get; set; }

        /// <summary>
        /// Gets or sets the unread message count
        /// </summary>
        public int UnreadMessages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can send messages
        /// </summary>
        public bool CanSendMessages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is an evaluator
        /// </summary>
        public bool IsEvaluator { get; set; }

        /// <summary>
        /// Gets or sets the current customer identifier
        /// </summary>
        public int CurrentCustomerId { get; set; }
    }
}
