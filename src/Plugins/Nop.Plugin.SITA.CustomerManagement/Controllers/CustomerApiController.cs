using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Nop.Plugin.SITA.CustomerManagement.Models;
using Nop.Plugin.SITA.CustomerManagement.Services;
using Nop.Services.Authentication;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.CustomerManagement.Controllers
{
	[Route("api/sita/customers")]
	[ApiController]
	public class CustomerApiController : ControllerBase
	{
		private readonly ICustomerApiService _customerApiService;
		private readonly IConfiguration _configuration;
		private readonly ICustomerService _customerService;
		private readonly IAuthenticationService _authenticationService;
		private readonly ICustomerRegistrationService customerRegistration;

		public CustomerApiController(ICustomerApiService customerApiService, IConfiguration configuration,
			ICustomerService customerService, 
			IAuthenticationService authenticationService, ICustomerRegistrationService customerRegistration)
		{
			_customerApiService = customerApiService;
			_configuration = configuration;
			_customerService = customerService;
			_authenticationService = authenticationService;
			this.customerRegistration = customerRegistration;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register(
			[FromBody] ExternalCustomerRegisterModel model/*,
			[FromHeader(Name = "security")] string apiKey*/)
		{
			//TODO: ELTON 20250808 MOVE THE KEY TO A APP SETTINGS 
			//var expectedKey = _configuration["CustomerManagementApiKey"];

			var expectedKey = "E6F9996A5C69BBE3EA3C99325D3BD";
			var apiKey = Request.Headers["security"].ToString();

			Console.WriteLine($"Expected API Key from config: '{expectedKey}'");
			Console.WriteLine($"Received API Key from header: '{apiKey}'");
			if (string.IsNullOrWhiteSpace(expectedKey) || apiKey != expectedKey)
				return Unauthorized();

			if (!ModelState.IsValid)
			{
				var errors = ModelState
					.Where(kvp => kvp.Value.Errors.Count > 0)
					.Select(kvp => new
					{
						Field = kvp.Key,
						Errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
					})
					.ToArray();

				return BadRequest(new
				{
					Message = "Validation failed",
					Errors = errors
				});
			}



			var customer = await _customerApiService.RegisterCustomerAsync(model);
			return Ok(new { customer.Id, customer.Email });
		}

		/*[HttpGet("login")]
		public async Task<IActionResult> Login([FromQuery] string id, [FromQuery] string returnUrl = "")
		{
			// Get customer by ID instead of email
			var customer = await _customerService.GetCustomerByEmployeeNumberAsync(id);
			Console.WriteLine("This is customer", customer);
			if (customer == null || !customer.Active || customer.Deleted)
			{
				return LocalRedirect("~/login");
			}

			await _authenticationService.SignInAsync(customer, true);
			return LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "~/" : returnUrl);
		}*/

		[HttpGet("login")]
		public async Task<IActionResult> Login([FromQuery] string id, [FromQuery] string returnUrl = "")
		{
			if (string.IsNullOrWhiteSpace(id))
				return BadRequest("Customer ID is required.");

			// Get customer by employee number / ID
			var customer = await _customerService.GetCustomerByEmployeeNumberAsync(id);
			if (customer == null || !customer.Active || customer.Deleted)
			{
				//return LocalRedirect("~/login");
				return Ok(new
				{
					Message = "Your user account is not active please consult your administrator."
				});
			}

			// Update last login date
			customer.LastLoginDateUtc = DateTime.UtcNow;
			await _customerService.UpdateCustomerAsync(customer);

			// Sign in customer without password
			await customerRegistration.SignInCustomerAsync(customer, returnUrl, true);

			// Redirect to return URL if provided, otherwise home page
			return LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "~/" : returnUrl);
		}




		[HttpPut("active")]
		public async Task<IActionResult> UpdateActiveStatus([FromBody] UpdateActiveStatusModel model)
		{
			var expectedKey = "E6F9996A5C69BBE3EA3C99325D3BD";
			var apiKey = Request.Headers["security"].ToString();
			if (string.IsNullOrWhiteSpace(expectedKey) || apiKey != expectedKey)
				return Unauthorized();

			//var customer = await _customerService.GetCustomerByEmailAsync(model.Email);
			//TODO: CHANGE THIS TO THE PEOPLE ID OF ITSM
			var customer = await _customerService.GetCustomerByEmployeeNumberAsync(model.Email);
			if (customer == null)
				return NotFound(new { Message = "Customer not found" });

			customer.Active = model.Active;
			await _customerService.UpdateCustomerAsync(customer);

			return Ok(new
			{
				Message = $"Customer '{model.Email}' active status updated to {model.Active}",
				customer.Id,
				customer.Email,
				customer.Active
			});
		}

	}
}
