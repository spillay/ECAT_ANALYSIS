using System;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Events;
using Nop.Services.Logging;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Events
{
    /// <summary>
    /// Handles customer registration to assign roles and save additional attributes
    /// </summary>
    public class CustomerRegisteredEventConsumer : IConsumer<CustomerRegisteredEvent>
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public CustomerRegisteredEventConsumer(
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILogger logger)
        {
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Handle the customer registered event
        /// </summary>
        /// <param name="eventMessage">Event message</param>
        public async Task HandleEventAsync(CustomerRegisteredEvent eventMessage)
        {
            if (eventMessage?.Customer == null)
                return;

            var customer = eventMessage.Customer;

            try
            {
                // Parse the CustomCustomerAttributesXML to extract our custom fields
                var attributesXml = customer.CustomCustomerAttributesXML;
                if (string.IsNullOrEmpty(attributesXml))
                {
                    await _logger.InformationAsync($"CustomerRegisteredEventConsumer: No custom attributes found for customer {customer.Id}");
                    return;
                }

                // Parse XML to extract values
                var userRole = ParseAttributeValue(attributesXml, "User Role");
                var managerSelection = ParseAttributeValue(attributesXml, "Manager Selection");
                var jobTitle = ParseAttributeValue(attributesXml, "Job Title");
                var department = ParseAttributeValue(attributesXml, "Department");
                var businessUnit = ParseAttributeValue(attributesXml, "Business Unit");

                await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Processing customer {customer.Id} - Role: '{userRole}', Manager: '{managerSelection}', Job: '{jobTitle}', Dept: '{department}', BU: '{businessUnit}'");

                // 1. Assign role based on selection
                if (!string.IsNullOrEmpty(userRole))
                {
                    await AssignRoleAsync(customer, userRole);
                }

                // 2. Save manager selection for buyers
                if (!string.IsNullOrEmpty(managerSelection) && int.TryParse(managerSelection, out var managerId))
                {
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.ManagerId, managerId);
                    await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Assigned manager {managerId} to buyer {customer.Id}");
                    
                    // Verify manager exists
                    var manager = await _customerService.GetCustomerByIdAsync(managerId);
                    if (manager == null)
                    {
                        await _logger.WarningAsync($"CustomerRegisteredEventConsumer: Selected manager {managerId} not found for buyer {customer.Id}");
                    }
                }

                // 3. Save job details to generic attributes
                if (!string.IsNullOrEmpty(jobTitle))
                {
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.JobTitle, jobTitle);
                    await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Saved job title '{jobTitle}' for customer {customer.Id}");
                }

                if (!string.IsNullOrEmpty(department))
                {
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.Department, department);
                    await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Saved department '{department}' for customer {customer.Id}");
                }

                if (!string.IsNullOrEmpty(businessUnit))
                {
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.BusinessUnit, businessUnit);
                    await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Saved business unit '{businessUnit}' for customer {customer.Id}");
                }

                await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Successfully processed registration for customer {customer.Id} with role '{userRole}'");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"CustomerRegisteredEventConsumer: Error processing customer registration for {customer.Id}", ex);
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Parse a specific attribute value from the XML
        /// </summary>
        private string ParseAttributeValue(string attributesXml, string attributeName)
        {
            try
            {
                var xDoc = XDocument.Parse(attributesXml);
                
                // Find the attribute with matching Name
                var attribute = xDoc.Descendants("CustomerAttribute")
                    .FirstOrDefault(a => a.Element("Name")?.Value == attributeName);

                if (attribute == null)
                    return null;

                // Get the selected value
                var valueElement = attribute.Element("Value");
                return valueElement?.Value;
            }
            catch (Exception ex)
            {
                _logger.Error($"CustomerRegisteredEventConsumer: Error parsing customer attribute '{attributeName}' from XML", ex);
                return null;
            }
        }

        /// <summary>
        /// Assign the appropriate role to the customer
        /// </summary>
        private async Task AssignRoleAsync(Customer customer, string roleName)
        {
            // Map display name to system role name
            var roleSystemName = roleName switch
            {
                "Buyer" => "Buyers",
                "Manager" => "Managers",
                "Supplier" => "Suppliers",
                "Tender Office Staff" => "TenderOffice",
                _ => null
            };

            if (string.IsNullOrEmpty(roleSystemName))
            {
                await _logger.WarningAsync($"CustomerRegisteredEventConsumer: Unknown role '{roleName}' for customer {customer.Id}");
                return;
            }

            // Get the role
            var allRoles = await _customerService.GetAllCustomerRolesAsync();
            var role = allRoles.FirstOrDefault(r => r.SystemName == roleSystemName || r.Name == roleSystemName);

            if (role == null)
            {
                await _logger.WarningAsync($"CustomerRegisteredEventConsumer: Role '{roleSystemName}' not found in system");
                return;
            }

            // Check if already assigned
            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
            if (customerRoles.Any(r => r.Id == role.Id))
            {
                await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Customer {customer.Id} already has role '{roleSystemName}'");
                return;
            }

            // Assign the role
            await _customerService.AddCustomerRoleMappingAsync(
                new CustomerCustomerRoleMapping
                {
                    CustomerId = customer.Id,
                    CustomerRoleId = role.Id
                });

            await _logger.InformationAsync($"CustomerRegisteredEventConsumer: Assigned role '{roleSystemName}' to customer {customer.Id}");
        }

        #endregion
    }
}
