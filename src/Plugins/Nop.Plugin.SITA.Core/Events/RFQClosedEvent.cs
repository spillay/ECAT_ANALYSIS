using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Events
{
    /// <summary>
    /// RFQ closed event
    /// </summary>
    public partial class RFQClosedEvent
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="rfq">RFQ</param>
        public RFQClosedEvent(SitaRFQ rfq)
        {
            RFQ = rfq;
        }

        /// <summary>
        /// RFQ
        /// </summary>
        public SitaRFQ RFQ { get; }
    }
}
