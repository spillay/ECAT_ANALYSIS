using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Configuration;
using Nop.Core.Infrastructure;
using Nop.Services.Logging;


namespace Nop.Plugin.SITA.Core.Services.Integration.CSD
{
    /// <summary>
    /// CSD (Central Supplier Database) integration service implementation
    /// </summary>
    public class CsdIntegrationService : ICsdIntegrationService
    {
        protected readonly HttpClient _httpClient;
        protected readonly ILogger _logger;
        protected readonly IConfiguration _configuration;

        protected string Email;
        protected string Password;
        protected string AuthUrl;
        protected string ValidationUrl;
        protected string ProxyUrl;
        protected string ProxyPort;
        protected string ProxyUsername;
        protected string ProxyPassword;
        protected Boolean ProxyOff;
        protected string localCSD;

        #region Constructor

        public CsdIntegrationService(HttpClient httpClient, ILogger logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;

            // Load credentials from configuration with fallback to test values
            Email = _configuration["ApiIntegrationSettings:CsdUsername"] ?? "test@example.com";
            Password = _configuration["ApiIntegrationSettings:CsdPassword"] ?? "testpassword";
            AuthUrl = _configuration["ApiIntegrationSettings:AuthUrl"] ?? "https://csd-test.example.com/auth";
            ValidationUrl = _configuration["ApiIntegrationSettings:CsdValidationUrl"] ?? "https://csd-test.example.com/validate";
            ProxyUrl = _configuration["ApiIntegrationSettings:ProxyUrl"] ?? "";
            ProxyPort = _configuration["ApiIntegrationSettings:ProxyPort"] ?? "3128";
            ProxyUsername = _configuration["ApiIntegrationSettings:ProxyUsername"] ?? "proxyuser";
            ProxyPassword = _configuration["ApiIntegrationSettings:ProxyPassword"] ?? "proxypassword";
            localCSD = _configuration["ApiIntegrationSettings:localCSD"] ?? "localhost";

            var sProxyOff = _configuration["ApiIntegrationSettings:ProxyOff"] ?? "false";
            if (sProxyOff == "true")
            {
                ProxyOff = true;
            }
            else
            {
                ProxyOff = false;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Verify supplier registration in CSD
        /// </summary>
        /// <param name="mAAANumber">MAAA supplier number</param>
        /// <returns>Verification response</returns>
        public async Task<bool> VerifySupplierIsRegisteredAsync(string mAAANumber)
        {
            if (string.IsNullOrWhiteSpace(mAAANumber))
                return false;

            var evaluationResult = await GetSupplierEvaluationDetailsAsync(mAAANumber);
            return evaluationResult?.IsRegistered == true && evaluationResult?.IsActive == true;
        }

        /// <summary>
        /// Get full supplier details from CSD and parse into evaluation result
        /// </summary>
        /// <param name="mAAANumber">MAAA supplier number</param>
        /// <returns>Comprehensive supplier evaluation result</returns>
        public async Task<CsdSupplierEvaluationResult> GetSupplierEvaluationDetailsAsync(string mAAANumber)
        {
            await _logger.InformationAsync($"[CSD] Getting supplier details for {mAAANumber}");
            if (string.IsNullOrWhiteSpace(mAAANumber))
                return null;

            //var token = await AuthenticateAsync();
            //if (string.IsNullOrWhiteSpace(token))
            //   return null;
            var supplierRequest = "{\"maaanumber\":\"" + mAAANumber + "\"}";

            //var requestXml = $@"<GetSupplierDetailRequest xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
            //                <SupplierNumber>{mAAANumber}</SupplierNumber>
            //            </GetSupplierDetailRequest>";
            
            var httpClient2 = getHttpClient();

            var httpContent = new StringContent(supplierRequest, Encoding.UTF8, "application/json");
            //httpClient2.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            //_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                //var response = await _httpClient.PostAsync(ValidationUrl, httpContent);
                var response = await httpClient2.PostAsync(localCSD, httpContent);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseXml = await response.Content.ReadAsStringAsync();
                    _logger.Information(responseXml);
                    // Parse the XML response
                    var supplierDetails = ParseSupplierDetailsXml(responseXml);
                    if (supplierDetails != null)
                    {
                        // Convert to evaluation result
                        var evaluationResult = ConvertToEvaluationResult(supplierDetails, responseXml);
                        await _logger.InformationAsync($"[CSD] Successfully retrieved and parsed supplier details for {mAAANumber}");
                        return evaluationResult;
                    }
                    else
                    {
                        await _logger.WarningAsync($"[CSD] Could not parse supplier details for {mAAANumber}");
                        return null;
                    }
                }
                else
                {
                    await _logger.ErrorAsync($"[CSD] Failed to get supplier details with status code: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"[CSD] Error getting supplier details: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// Parse XML response into CsdSupplierDetails object
        /// </summary>
        private CsdSupplierDetails ParseSupplierDetailsXml(string xmlResponse)
        {
            try
            {
                var xmlReaderSettings = new XmlReaderSettings
                {
                    IgnoreWhitespace = true,
                    IgnoreComments = true
                };

                using var stringReader = new StringReader(xmlResponse);
                using var xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);

                var serializer = new XmlSerializer(typeof(CsdSupplierDetails));
                return (CsdSupplierDetails)serializer.Deserialize(xmlReader);
            }
            catch (Exception ex)
            {
                _logger.ErrorAsync($"[CSD] Error parsing XML response: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// Convert CsdSupplierDetails to evaluation result
        /// </summary>
        private CsdSupplierEvaluationResult ConvertToEvaluationResult(CsdSupplierDetails details, string rawXml)
        {
            var result = new CsdSupplierEvaluationResult
            {
                SupplierNumber = details.IdentificationDetails?.SupplierNumber,
                LegalName = details.IdentificationDetails?.LegalName,
                IsActive = details.IdentificationDetails?.IsActive ?? false,
                IsRegistered = true, // If we got a response, they are registered
                RawXmlResponse = rawXml,
                DataRetrievedDate = DateTime.Now
            };

            // Tax Compliance
            if (details.TaxDetails != null)
            {
                result.IsTaxCompliant = details.TaxDetails.IsValidCertificate;
                result.TaxComplianceStatus = details.TaxDetails.ValidationResponse;
                result.TaxClearanceExpiryDate = details.TaxDetails.TaxClearanceCertificateExpiryDate == DateTime.MinValue ?
                    null : details.TaxDetails.TaxClearanceCertificateExpiryDate;
                result.LastVerificationDate = details.TaxDetails.LastVerificationDate == DateTime.MinValue ?
                    null : details.TaxDetails.LastVerificationDate;
            }

            // BEE Information
            if (details.BBBEEDetails != null)
            {
                result.HasValidBEECertificate = details.BBBEEDetails.CertificateExpiryDate > DateTime.Now;
                result.BEECertificateExpiryDate = details.BBBEEDetails.CertificateExpiryDate == DateTime.MinValue ?
                    null : details.BBBEEDetails.CertificateExpiryDate;
                result.BlackOwnership = details.BBBEEDetails.BlackOwnership;
                result.BlackWomanOwnership = details.BBBEEDetails.BlackWomanOwnership;

                // Calculate total BEE score (simplified - could be more complex)
                result.TotalBEEScore = details.BBBEEDetails.OwnershipScore +
                                      details.BBBEEDetails.ManagementControlScore +
                                      details.BBBEEDetails.EmploymentEquityScore +
                                      details.BBBEEDetails.SkillsDevelopmentScore +
                                      details.BBBEEDetails.PreferentialProcurementScore +
                                      details.BBBEEDetails.EnterpriseDevelopmentScore +
                                      details.BBBEEDetails.SocioEconomicDevelopmentScore;
            }

            // Business Status
            if (details.IdentificationDetails != null)
            {
                result.BusinessStatus = details.IdentificationDetails.BusinessStatusName;
                result.BusinessStatusLastVerificationDate = details.IdentificationDetails.BusinessStatusLastVerificationDate == DateTime.MinValue ?
                    null : details.IdentificationDetails.BusinessStatusLastVerificationDate;

                // Check for restrictions and flags
                foreach (var flag in details.IdentificationDetails.SupplierFlags ?? new List<SupplierFlag>())
                {
                    if (flag.SupplierFlagType?.ToLowerInvariant() == "restricted" && flag.SupplierFlagValue)
                    {
                        result.IsRestricted = true;
                    }

                    if (flag.SupplierFlagValue)
                    {
                        result.SupplierFlags.Add($"{flag.SupplierFlagType}: {flag.SupplierFlagDescription}");
                    }
                }
            }

            // Director Flags
            if (details.DirectorDetails?.SupplierDirectors != null)
            {
                foreach (var director in details.DirectorDetails.SupplierDirectors)
                {
                    foreach (var flag in director.DirectorFlags ?? new List<DirectorFlag>())
                    {
                        if (flag.SupplierFlagValue)
                        {
                            result.DirectorFlags.Add($"{director.Name} {director.Surname}: {flag.SupplierFlagType} - {flag.SupplierFlagDescription}");
                        }
                    }
                }
            }

            // Banking
            result.HasValidBankAccount = details.BankingDetails?.BankAccountList?.Any(b => b.IsPreferred) ?? false;

            // Contact Information
            var primaryContact = details.ContactDetails?.SupplierContacts?.FirstOrDefault(c => c.IsPreferred);
            if (primaryContact != null)
            {
                result.PrimaryContactEmail = primaryContact.EmailAddress;
                result.PrimaryContactPhone = primaryContact.CellphoneNumber ?? primaryContact.TelephoneNumber;
            }

            // Address
            var primaryAddress = details.AddressDetails?.SupplierAddressList?.FirstOrDefault(a => a.IsPreferred);
            if (primaryAddress != null)
            {
                result.PrimaryAddress = $"{primaryAddress.AddressLine1} {primaryAddress.AddressLine2}".Trim();
                result.Province = primaryAddress.ProvinceName;
            }

            return result;
        }

        /// <summary>
        /// Check if supplier has valid BEE certificate
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>True if BEE certificate is valid and not expired</returns>
        public async Task<bool> ValidateBeeCertificateAsync(string csdNumber)
        {
            if (string.IsNullOrWhiteSpace(csdNumber))
                return false;

            try
            {
                var evaluationResult = await GetSupplierEvaluationDetailsAsync(csdNumber);
                return evaluationResult?.HasValidBEECertificate == true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"[CSD] Error validating BEE certificate: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Check if supplier has valid tax clearance
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>True if tax clearance is valid</returns>
        public async Task<bool> ValidateTaxClearanceAsync(string csdNumber)
        {
            if (string.IsNullOrWhiteSpace(csdNumber))
                return false;

            try
            {
                var evaluationResult = await GetSupplierEvaluationDetailsAsync(csdNumber);
                return evaluationResult?.IsTaxCompliant == true &&
                       (evaluationResult.TaxClearanceExpiryDate == null || evaluationResult.TaxClearanceExpiryDate > DateTime.Now);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"[CSD] Error validating tax clearance: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Get supplier's BEE level and certificate details
        /// </summary>
        /// <param name="csdNumber">CSD supplier number</param>
        /// <returns>BEE certificate information</returns>
        public async Task<string> GetBeeCertificateDetailsAsync(string csdNumber)
        {
            if (string.IsNullOrWhiteSpace(csdNumber))
                return null;

            try
            {
                var evaluationResult = await GetSupplierEvaluationDetailsAsync(csdNumber);
                if (evaluationResult == null)
                    return null;

                var beeInfo = new StringBuilder();
                beeInfo.AppendLine($"BEE Certificate Valid: {evaluationResult.HasValidBEECertificate}");

                if (evaluationResult.BEECertificateExpiryDate.HasValue)
                    beeInfo.AppendLine($"Certificate Expiry: {evaluationResult.BEECertificateExpiryDate.Value:yyyy-MM-dd}");

                beeInfo.AppendLine($"Black Ownership: {evaluationResult.BlackOwnership}%");
                beeInfo.AppendLine($"Black Woman Ownership: {evaluationResult.BlackWomanOwnership}%");
                beeInfo.AppendLine($"Total BEE Score: {evaluationResult.TotalBEEScore}");

                return beeInfo.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"[CSD] Error getting BEE certificate details: {ex.Message}", ex);
                return null;
            }
        }
        private  HttpClient getHttpClient() {
            //var proxy = new WebProxy
            //{
            //    Address = new Uri($"http://{ProxyUrl}:{ProxyPort}"),
            //    BypassProxyOnLocal = false,
            //    UseDefaultCredentials = false
            //};

            //proxy.Credentials = new NetworkCredential(ProxyUsername, ProxyPassword);

            //var httpClientHandler = new HttpClientHandler
            //{
            //    Proxy = proxy,
            //    UseProxy = false
            //};
            //var httpClient2 = new HttpClient(httpClientHandler);
            var httpClient2 = new HttpClient();
            httpClient2.Timeout = TimeSpan.FromSeconds(500);
            return httpClient2;
        }
        public async Task<string> AuthenticateAsync()
        {
            await _logger.InformationAsync("[CSD] Authenticating Async");
            var requestXml = $@"<AuthenticationRequest xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                                    <Email>{Email}</Email>
                                    <Password>{Password}</Password>
                                    <AcceptTermsandConditions>true</AcceptTermsandConditions>
                                </AuthenticationRequest>";


            var httpClient2 = getHttpClient();

            await _logger.InformationAsync("[CSD] HttpClient created with proxy");
            
            var httpContent = new StringContent(requestXml, Encoding.UTF8, "application/xml");
            try
            {
                await _logger.InformationAsync($"[CSD] {requestXml}");
                var response = await httpClient2.PostAsync(AuthUrl, httpContent);
                //var response = await _httpClient.PostAsync(AuthUrl, httpContent);
                await _logger.InformationAsync($"[CSD] Response: {response.StatusCode} {response}");
                if (response.IsSuccessStatusCode)
                {
                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    var serializer = new XmlSerializer(typeof(AuthenticationResponse));
                    var authResponse = (AuthenticationResponse)serializer.Deserialize(responseStream);
                    if (authResponse?.Token == null)
                    {
                        await _logger.ErrorAsync($"[CSD] Authentication failed: No token received");
                    }
                    return authResponse?.Token;
                }
                else
                {
                    await _logger.ErrorAsync($"[CSD] Authentication failed with status code: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"[CSD] Error during authentication: {ex.Message}", ex);
                return null;
            }
        }
        #endregion
    }

    [XmlRoot("AuthenticationResponse")]
    public class AuthenticationResponse
    {
        public string Token { get; set; }
        public DateTime TokenCreatedDateTime { get; set; }
        public DateTime TokenExpireDateTime { get; set; }
        public bool LockoutEnabled { get; set; }
        public bool IsSuspended { get; set; }
        public bool IsAccountActive { get; set; }
        public string MaaaNumber { get; set; }
        public string Otp { get; set; }
        public string SAIDNumber { get; set; }
        public string Name { get; set; }

        public string Surname { get; set; }

        public string EmailAddress { get; set; }

        public string CellphoneNumber { get; set; }

        public string LegalName { get; set; }

        public string AddressLine1 { get; set; }

        public string ProvinceName { get; set; }

        public string CountryName { get; set; }

        public string CityName { get; set; }

        public string PostalCode { get; set; }
        public bool SitaAccreditation { get; set; }

    }
}