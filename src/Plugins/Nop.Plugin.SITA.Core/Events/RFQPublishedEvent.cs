using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Events
{
    /// <summary>
    /// RFQ published event
    /// </summary>
    public partial class RFQPublishedEvent
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="rfq">RFQ</param>
        public RFQPublishedEvent(SitaRFQ rfq)
        {
            RFQ = rfq;
        }

        /// <summary>
        /// RFQ
        /// </summary>
        public SitaRFQ RFQ { get; }
    }
}
