using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Nop.Plugin.Custom.GetOtp.Services
{
    public class GetOtpService
    {
        private readonly ILogger<GetOtpService> _logger;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GetOtpService(HttpClient httpClient, ILogger<GetOtpService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration;
        }

        public async Task<OtpResponse> GetOtpAsync(string phoneNumber, string email)
        {
            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Invalid input: phoneNumber or email is empty.");
                return null;
            }

            //string url = $"https://www.eservices.gov.za/tonkana/rest/members/sending/{phoneNumber}/{email}";
            var url = $"{_configuration["ApiIntegrationSettings:OtpUrlBase"]}/{phoneNumber}/{email}";

            try
            {
                /*_logger.LogInformation($"Requesting OTP from {url}");
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"OTP response received: {jsonResponse}");
                    return JsonConvert.DeserializeObject<OtpResponse>(jsonResponse);
                }
                else
                {
                    string errorMsg = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to get OTP: {response.StatusCode} - {errorMsg}");
                    return null;
                }*/
                //var otpResponse = JsonConvert.DeserializeObject<OtpResponse>(jsonResponse);

                return new OtpResponse { Otp = "12345" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching OTP");
                return null;
            }
        }
    }

    public class OtpResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Otp { get; set; }
    }
}
