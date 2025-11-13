namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents supplier selection mode for RFQ distribution
    /// </summary>
    public enum SupplierSelectionMode
    {
        /// <summary>
        /// Send RFQ to all suppliers in the province (default for budgets > 1 million)
        /// </summary>
        AllSuppliers = 0,

        /// <summary>
        /// Use supplier rotation to select a limited number of suppliers (default for budgets <= 1 million)
        /// </summary>
        SupplierRotation = 1
    }
}