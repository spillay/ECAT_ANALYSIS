using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Nop.Services.Vendors;

namespace Nop.Plugin.Custom.ApiIntegration.Services
{
    public class ApiAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiAuthService> _logger;
        private readonly IVendorService _vendorService;
        private readonly IConfiguration _configuration;

        //private const string ApiUrl = "https://uatapi.csd.gov.za/api/Authenticate";
        //private const string CsdValidationUrl = "https://uatapi.csd.gov.za/api/Supplier/GetSupplierDetailsFull";
        


        public ApiAuthService(HttpClient httpClient, ILogger<ApiAuthService> logger, 
            IVendorService vendorService,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _vendorService = vendorService;
            _configuration = configuration;
        }

        public async Task<AuthenticationResponse> AuthenticateUserAsync(string email, string password, string userMaaaNumber)
        {
            string apiUrl = _configuration["ApiIntegrationSettings:AuthUrl"];
            
            var requestXml = $@"<AuthenticationRequest xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                                    <Email>{email}</Email>
                                    <Password>{password}</Password>
                                    <AcceptTermsandConditions>true</AcceptTermsandConditions>
                                </AuthenticationRequest>";

            var httpContent = new StringContent(requestXml, Encoding.UTF8, "application/xml");

            try
            {
                var response = await _httpClient.PostAsync(apiUrl, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    var serializer = new XmlSerializer(typeof(AuthenticationResponse));
                    var authResponse = (AuthenticationResponse)serializer.Deserialize(responseStream);

                    if (authResponse?.Token != null)
                    {
                        //string maaaNumber = await GetMaaaNumberAsync(authResponse.Token, userMaaaNumber);
                        //authResponse.MaaaNumber = maaaNumber;
                        var supplierDetails = await GetMaaaNumberAsync(authResponse.Token, userMaaaNumber);
                        authResponse.MaaaNumber = supplierDetails?.SupplierIdentificationDetails?.SupplierNumber;
                        
                        authResponse.Name = supplierDetails?.SupplierContactDetails?.SupplierContacts
                                          ?.FirstOrDefault()?.MasterSupplierContactDetail?.Name;
                        
                        authResponse.Surname = supplierDetails?.SupplierContactDetails?.SupplierContacts
                                          ?.FirstOrDefault()?.MasterSupplierContactDetail?.Surname;
                        
                        authResponse.EmailAddress = supplierDetails?.SupplierContactDetails?.SupplierContacts
                                          ?.FirstOrDefault()?.MasterSupplierContactDetail?.EmailAddress;

                        authResponse.CellphoneNumber = supplierDetails?.SupplierContactDetails?.SupplierContacts
                                          ?.FirstOrDefault()?.MasterSupplierContactDetail?.CellphoneNumber;

                        authResponse.AddressLine1 = supplierDetails?.SupplierAddressDetails?.SupplierAddressList
                                          ?.FirstOrDefault()?.MasterSupplierAddress?.AddressLine1;

                        authResponse.PostalCode = supplierDetails?.SupplierAddressDetails?.SupplierAddressList
                                          ?.FirstOrDefault()?.MasterSupplierAddress?.PostalCode;

                        authResponse.CityName = supplierDetails?.SupplierAddressDetails?.SupplierAddressList
                                          ?.FirstOrDefault()?.MasterSupplierAddress?.CityName;

                        authResponse.SAIDNumber = supplierDetails?.SupplierContactDetails?.SupplierContacts
                                          ?.FirstOrDefault()?.MasterSupplierContactDetail?.SAIDNumber;
                       
                        authResponse.LegalName = supplierDetails?.SupplierIdentificationDetails?.LegalName;

                        authResponse.CountryName = supplierDetails?.SupplierIdentificationDetails?.CountryOfOriginName;

                        authResponse.ProvinceName = supplierDetails?.SupplierAddressDetails?.SupplierAddressList?.FirstOrDefault()?.MasterSupplierAddress?.ProvinceName;




                        //TODO: TEMP REMOVAL
                        if (!string.IsNullOrEmpty(authResponse.MaaaNumber))
                        {
                            //string testMaaaNumber = "MAAA0001023";
                            bool exists = await _vendorService.MaaaNumberExistsAsync(authResponse.MaaaNumber);
                            
                                authResponse.SitaAccreditation = exists;
                            if (authResponse.SitaAccreditation)
                            {
                                authResponse.Otp = "15986";
                                //var otpResponse = await GetOtpAsync("0722153138", "elton.oliver@sita.co.za");
                                var otpResponse = await GetOtpAsync(authResponse.CellphoneNumber, authResponse.EmailAddress);
                                if (otpResponse == null)
                                 {
                                     authResponse.Otp = "12345";

                                 }
                                 else
                                 {
                                    //TODO: 2025-05-28 REMOVE THIS FOR PRODUCTION
                                     //authResponse.Otp = otpResponse.Otp;

                                    // TESTING ONLY
                                    authResponse.Otp = "12345";
                                }
                            }
                            else
                            {
                                authResponse.SitaAccreditation = false;
                            }
                            
                                // var otpResponse = await GetOtpAsync("0722153138", "elton.oliver@sita.co.za");
                                /* if(otpResponse == null)
                                 {
                                     authResponse.Otp = "15986";

                                 }
                                 else
                                 {
                                     authResponse.Otp = otpResponse.Otp;
                                 }*/

                                //FOR TESTING PURELY
                                //authResponse.Otp = "15986";
                            
                            


                        }
                    }

                    return authResponse;
                }
                else
                {
                    _logger.LogError($"Authentication failed: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication");
                return null;
            }
        }

        //public async Task<string> GetMaaaNumberAsync(string token, string umn)
        public async Task<CsdValidationResponse> GetMaaaNumberAsync(string token, string umn)
        {
            string csdValidationUrl = _configuration["ApiIntegrationSettings:CsdValidationUrl"];
            var requestXml = $@"<GetSupplierDetailRequest xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema'>
                            <SupplierNumber>{umn}</SupplierNumber>
                        </GetSupplierDetailRequest>";

            var httpContent = new StringContent(requestXml, Encoding.UTF8, "application/xml");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await _httpClient.PostAsync(csdValidationUrl, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    

                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    var serializer = new XmlSerializer(typeof(CsdValidationResponse));
                    var supplierDetails = (CsdValidationResponse)serializer.Deserialize(responseStream);

                    if (supplierDetails?.SupplierIdentificationDetails.SupplierNumber == umn)
                    {
                        //return umn;
                        return supplierDetails;
                    }
                    
                }
                else
                {
                    _logger.LogError($"MAAA number check failed: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during MAAA number check");
            }

            return null;
        }

        public async Task<OtpResponse> GetOtpAsync(string phoneNumber, string email)
        {
            //var url = $"https://www.eservices.gov.za/tonkana/rest/members/sending/{phoneNumber}/{email}";
            //var url = $"http://10.125.107.21:8080/tonkana/rest/members/sending/{phoneNumber}/{email}";
            var url = $"{_configuration["ApiIntegrationSettings:OtpUrlBase"]}/{ phoneNumber}/{ email}";

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<OtpResponse>(jsonResponse);
                }
                else
                {
                    _logger.LogError($"Failed to get OTP: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching OTP");
                return null;
            }
        }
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

    [XmlRoot("SupplierDetailsFull")]
    public class CsdValidationResponse
    {
        [XmlElement("SupplierIdentificationDetails")]
        public SupplierIdentificationDetails SupplierIdentificationDetails { get; set; }

        [XmlElement("SupplierContactDetails")]
        public SupplierContactDetails SupplierContactDetails { get; set; }

        [XmlElement("SupplierAddressDetails")]
        public SupplierAddressDetails SupplierAddressDetails { get; set; }
    }

    public class SupplierIdentificationDetails
    {
        [XmlElement("UniqueRegistrationReferenceNumber")]
        public string UniqueRegistrationReferenceNumber { get; set; }

        [XmlElement("SupplierNumber")]
        public string SupplierNumber { get; set; }

        [XmlElement("SupplierInactiveReason")]
        public string SupplierInactiveReason { get; set; }

        [XmlElement("SupplierInactiveDate")]
        public DateTime SupplierInactiveDate { get; set; }

        [XmlElement("IsAssociated")]
        public bool IsAssociated { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlElement("SupplierTypeCode")]
        public string SupplierTypeCode { get; set; }

        [XmlElement("SupplierTypeName")]
        public string SupplierTypeName { get; set; }

        [XmlElement("SupplierSubClassificationID")]
        public string SupplierSubClassificationID { get; set; }

        [XmlElement("SupplierSubTypeCode")]
        public string SupplierSubTypeCode { get; set; }

        [XmlElement("SupplierSubTypeName")]
        public string SupplierSubTypeName { get; set; }

        [XmlElement("GovernmentTypeID")]
        public string GovernmentTypeID { get; set; }

        [XmlElement("GovernmentTypeCode")]
        public string GovernmentTypeCode { get; set; }

        [XmlElement("GovernmentTypeName")]
        public string GovernmentTypeName { get; set; }

        [XmlElement("IDTypeID")]
        public string IDTypeID { get; set; }

        [XmlElement("IDTypeCode")]
        public string IDTypeCode { get; set; }

        [XmlElement("IDTypeName")]
        public string IDTypeName { get; set; }

        [XmlElement("LegalName")]
        public string LegalName { get; set; }

        [XmlElement("CountryOfOriginName")]
        public string CountryOfOriginName { get; set; }
    }

    [XmlRoot("SupplierContactDetails")]
    public class SupplierContactDetails
    {
        [XmlElement("SupplierContacts")]
        public List<SupplierContact> SupplierContacts { get; set; }
    }

    public class SupplierContact
    {
        [XmlElement("MasterSupplierContactDetail")]
        public MasterSupplierContactDetail MasterSupplierContactDetail { get; set; }
    }

    public class MasterSupplierContactDetail
    {
        [XmlElement("ContactID")]
        public int ContactID { get; set; }

        [XmlElement("ContactTypeCode")]
        public string ContactTypeCode { get; set; }

        [XmlElement("ContactTypeName")]
        public string ContactTypeName { get; set; }

        [XmlElement("IsPreferred")]
        public bool IsPreferred { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Surname")]
        public string Surname { get; set; }

        [XmlElement("IdentificationTypeCode")]
        public string IdentificationTypeCode { get; set; }

        [XmlElement("IdentificationTypeName")]
        public string IdentificationTypeName { get; set; }

        [XmlElement("SAIDNumber")]
        public string SAIDNumber { get; set; }

        [XmlElement("EmailAddress")]
        public string EmailAddress { get; set; }

        [XmlElement("CellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [XmlElement("TelephoneNumber")]
        public string TelephoneNumber { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlElement("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [XmlElement("CreatedBy")]
        public string CreatedBy { get; set; }

        [XmlElement("UpdatedDate")]
        public DateTime UpdatedDate { get; set; }

        [XmlElement("UpdatedBy")]
        public string UpdatedBy { get; set; }

        [XmlElement("SupplierNumber")]
        public string SupplierNumber { get; set; }
    }

    [XmlRoot("SupplierAddressDetails")]
    public class SupplierAddressDetails
    {
        [XmlElement("SupplierAddressList")]
        public List<SupplierAddress> SupplierAddressList { get; set; }
    }

    public class SupplierAddress
    {
        [XmlElement("MasterSupplierAddress")]
        public MasterSupplierAddress MasterSupplierAddress { get; set; }
    }

    public class MasterSupplierAddress
    {
        [XmlElement("SupplierAddressID")]
        public int SupplierAddressID { get; set; }

        [XmlElement("AddressTypeCode")]
        public string AddressTypeCode { get; set; }

        [XmlElement("AddressTypeName")]
        public string AddressTypeName { get; set; }

        [XmlElement("AddressLine1")]
        public string AddressLine1 { get; set; }


        [XmlElement("AddressLine2")]
        public string AddressLine2 { get; set; }

        [XmlElement("PostalCode")]
        public string PostalCode { get; set; }

        [XmlElement("CityName")]
        public string CityName { get; set; }

        [XmlElement("Suburb")]
        public string Suburb { get; set; }

        [XmlElement("CountryID")]
        public string CountryID { get; set; }

        [XmlElement("CountryCode")]
        public string CountryCode { get; set; }

        [XmlElement("CountryName")]
        public string CountryName { get; set; }

        [XmlElement("IsPreferred")]
        public bool IsPreferred { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlElement("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [XmlElement("CreatedBy")]
        public string CreatedBy { get; set; }

        [XmlElement("UpdatedDate")]
        public DateTime UpdatedDate { get; set; }

        [XmlElement("UpdatedBy")]
        public string UpdatedBy { get; set; }

        [XmlElement("SupplierNumber")]
        public string SupplierNumber { get; set; }

        [XmlElement("ProvinceName")]
        public string ProvinceName { get; set; }
    }

    public class OtpResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public string Otp {  get; set; }
    }
}
