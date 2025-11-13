namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents scoring model enumeration for RFQ evaluation
    /// </summary>
    public enum ScoringModel
    {
        /// <summary>
        /// 80% price, 20% preferential goals
        /// </summary>
        Model8020 = 10,

        /// <summary>
        /// 90% price, 10% preferential goals
        /// </summary>
        Model9010 = 20
    }
}
