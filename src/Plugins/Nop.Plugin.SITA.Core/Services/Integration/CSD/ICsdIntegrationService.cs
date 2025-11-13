

namespace Nop.Plugin.SITA.Core.Services.Integration.CSD
{
    /// <summary>
    /// CSD (Central Supplier Database) integration service interface
    /// </summary>
    public interface ICsdIntegrationService
    {
        /// <summary>
        /// Verify supplier registration in CSD
        /// </summary>
        /// <param name="mAAANumber">MAAA supplier number</param>
        /// <returns>Verification response</returns>
        Task<bool> VerifySupplierIsRegisteredAsync(string mAAANumber);

        /// <summary>
        /// Get full supplier details from CSD and parse into evaluation result
        /// </summary>
        /// <param name="mAAANumber">MAAA supplier number</param>
        /// <returns>Comprehensive supplier evaluation result</returns>
        Task<CsdSupplierEvaluationResult> GetSupplierEvaluationDetailsAsync(string mAAANumber);

        /// <summary>
        /// Check if supplier has valid BEE certificate
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>True if BEE certificate is valid and not expired</returns>
        Task<bool> ValidateBeeCertificateAsync(string csdNumber);

        /// <summary>
        /// Check if supplier has valid tax clearance
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>True if tax clearance is valid</returns>
        Task<bool> ValidateTaxClearanceAsync(string csdNumber);

        /// <summary>
        /// Get supplier's BEE level and certificate details
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>BEE certificate information</returns>
        Task<string> GetBeeCertificateDetailsAsync(string csdNumber);
    }
}