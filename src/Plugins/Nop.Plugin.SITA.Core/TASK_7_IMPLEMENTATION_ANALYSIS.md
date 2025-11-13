# Task 7: Manager Registration & Selection UI - Implementation Analysis

## Executive Summary

After studying the existing NopCommerce registration system and SITA plugin architecture, the recommended approach is to create a **CustomerRegisteredEventConsumer** in the SITA.Core plugin that:
1. Intercepts customer registration
2. Parses custom customer attributes from registration form
3. Assigns appropriate role based on "User Role" selection
4. Saves manager selection and job details to GenericAttributes

This approach is **clean, maintainable, and follows NopCommerce best practices**.

---

## Current State Analysis

### 1. Customer Attributes System Already Exists

**Location**: `SitaCustomerAttributeNames.cs` in `Nop.Plugin.SITA.Core\Domain`

```csharp
public static class SitaCustomerAttributeNames
{
    public const string ManagerId = "ManagerId";
    public const string JobTitle = "JobTitle";
    public const string Department = "Department";
    public const string BusinessUnit = "BusinessUnit";
}
```

✅ **IMPORTANT**: These constants are already defined and being used by `ManagerBuyerService` to retrieve manager relationships and department information.

### 2. GenericAttributes Pattern Currently in Use

**Found in**: `ManagerBuyerService.cs`

```csharp
// Reading manager relationship
var managerId = await _genericAttributeService.GetAttributeAsync<int?>(buyer, SitaCustomerAttributeNames.ManagerId);

// Saving manager relationship
await _genericAttributeService.SaveAttributeAsync(buyer, SitaCustomerAttributeNames.ManagerId, managerId);

// Reading department
var buyerDepartment = await _genericAttributeService.GetAttributeAsync<string>(buyer, SitaCustomerAttributeNames.Department);
```

✅ **IMPORTANT**: The system is already designed to use GenericAttributes for storing these values, NOT customer attributes XML.

### 3. Customer Attributes XML vs GenericAttributes

**Two Storage Mechanisms in NopCommerce**:

| Feature | Customer Attributes XML | GenericAttributes |
|---------|------------------------|-------------------|
| Purpose | Store custom form values during registration | Store any key-value data on entities |
| Storage | `Customer.CustomCustomerAttributesXML` | `GenericAttribute` table |
| Access Pattern | Parse XML using `ICustomerAttributeParser` | Direct get/set with `IGenericAttributeService` |
| Use Case | Dynamic form fields configured in admin | Programmatic data storage |
| Current SITA Usage | None identified | ManagerId, JobTitle, Department, BusinessUnit |

### 4. NopCommerce Registration Flow

```
User visits /register
    ↓
GET Register (CustomerController.cs:757)
    ↓
PrepareRegisterModelAsync() - Loads customer attributes from database
    ↓
Render Register.cshtml
    ↓
User fills form including customer attributes section
    ↓
POST Register (CustomerController.cs:774)
    ↓
ParseCustomCustomerAttributesAsync() - Converts form to XML (line 799)
    ↓
CustomerRegistrationService.RegisterCustomerAsync() - Creates customer, assigns "Registered" role
    ↓
customer.CustomCustomerAttributesXML = customerAttributesXml (line 896)
    ↓
CustomerRegisteredEvent published (line 1015)
    ↓
Event consumers execute (THIS IS WHERE WE HOOK IN)
```

### 5. Event Consumer Pattern Already in Use

**Example**: `RFQPublishedEventConsumer.cs` in SITA.SupplierPortal

```csharp
public class RFQPublishedEventConsumer : IConsumer<RFQPublishedEvent>
{
    public async Task HandleEventAsync(RFQPublishedEvent eventMessage)
    {
        // Business logic executes after RFQ is published
    }
}
```

**Registration**: In `DependencyRegistrar` or `PluginNopStartup`:
```csharp
services.AddScoped<IConsumer<RFQPublishedEvent>, RFQPublishedEventConsumer>();
```

✅ **IMPORTANT**: NopCommerce publishes `CustomerRegisteredEvent` (line 1015 of CustomerController) that we can consume.

### 6. Role Assignment Pattern

**Found in**: Multiple SITA plugins

```csharp
// Get role by name
var managerRole = (await _customerService.GetAllCustomerRolesAsync())
    .FirstOrDefault(r => r.Name == "Managers" || r.SystemName == "Managers");

// Add role mapping
await _customerService.AddCustomerRoleMappingAsync(
    new CustomerCustomerRoleMapping 
    { 
        CustomerId = customer.Id, 
        CustomerRoleId = managerRole.Id 
    }
);

// Check if user has role
var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
return customerRoles.Any(r => r.Name == "Managers");
```

---

## Recommended Implementation Approach

### Phase 1: Create Customer Attributes in Admin Panel

**Navigate to**: Admin → Configuration → Settings → Customer Settings → Customer Form Fields

**Create 5 Customer Attributes**:

1. **User Role** (Required)
   - Control Type: `DropdownList`
   - Display Order: 1
   - Required: `Yes`
   - Values:
     - Buyer
     - Manager
     - Supplier
     - Tender Office Staff

2. **Manager Selection** (Conditional)
   - Control Type: `DropdownList`
   - Display Order: 2
   - Required: `No` (we'll make it required via JavaScript if role is Buyer)
   - Note: Values will be populated dynamically via AJAX

3. **Job Title** (Required)
   - Control Type: `TextBox`
   - Display Order: 3
   - Required: `Yes`

4. **Department** (Required)
   - Control Type: `TextBox`
   - Display Order: 4
   - Required: `Yes`

5. **Business Unit** (Required)
   - Control Type: `TextBox`
   - Display Order: 5
   - Required: `Yes`

### Phase 2: Create CustomerRegisteredEventConsumer

**File**: `Plugins/Nop.Plugin.SITA.Core/Events/CustomerRegisteredEventConsumer.cs`

```csharp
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
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public CustomerRegisteredEventConsumer(
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILogger logger,
            IWorkContext workContext)
        {
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _logger = logger;
            _workContext = workContext;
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
                }

                // 3. Save job details to generic attributes
                if (!string.IsNullOrEmpty(jobTitle))
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.JobTitle, jobTitle);

                if (!string.IsNullOrEmpty(department))
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.Department, department);

                if (!string.IsNullOrEmpty(businessUnit))
                    await _genericAttributeService.SaveAttributeAsync(customer, SitaCustomerAttributeNames.BusinessUnit, businessUnit);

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
                _logger.Error($"Error parsing customer attribute '{attributeName}' from XML", ex);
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
```

### Phase 3: Register Event Consumer

**File**: `Plugins/Nop.Plugin.SITA.Core/Infrastructure/PluginNopStartup.cs`

**Add to ConfigureServices method**:

```csharp
// Register event consumer for CustomerRegisteredEvent
services.AddScoped<IConsumer<CustomerRegisteredEvent>, CustomerRegisteredEventConsumer>();
```

### Phase 4: Add Manager Dropdown AJAX Endpoint

**File**: `Plugins/Nop.Plugin.SITA.eCatalogue/Controllers/ECatalogueController.cs`

```csharp
/// <summary>
/// Get list of managers for registration dropdown
/// </summary>
[HttpGet]
public async Task<IActionResult> GetManagers()
{
    try
    {
        // Get all customers with Manager role
        var managerRole = (await _customerService.GetAllCustomerRolesAsync())
            .FirstOrDefault(r => r.Name == "Managers" || r.SystemName == "Managers");

        if (managerRole == null)
            return Json(new { success = false, message = "Manager role not found" });

        var managers = await _customerService.GetAllCustomersAsync(
            customerRoleIds: new[] { managerRole.Id });

        var managerList = managers
            .Select(m => new
            {
                id = m.Id,
                name = $"{m.GetFullName()} ({m.Email})"
            })
            .OrderBy(m => m.name)
            .ToList();

        return Json(new { success = true, data = managerList });
    }
    catch (Exception ex)
    {
        await _logger.ErrorAsync("Error retrieving managers list", ex);
        return Json(new { success = false, message = "Error loading managers" });
    }
}
```

### Phase 5: Add JavaScript for Dynamic Manager Dropdown

**Option A**: Override Register.cshtml in eCatalogue plugin theme

**File**: `Plugins/Nop.Plugin.SITA.eCatalogue/Views/Customer/Register.cshtml`

Add this JavaScript at the bottom:

```html
@section scripts {
    <script>
        $(document).ready(function () {
            var userRoleDropdown = $('select[name*="customer_attribute"][id*="User Role"]');
            var managerDropdown = $('select[name*="customer_attribute"][id*="Manager Selection"]');
            var managerContainer = managerDropdown.closest('.inputs');

            if (userRoleDropdown.length && managerDropdown.length) {
                // Initially hide manager dropdown
                managerContainer.hide();

                // Load managers list
                function loadManagers() {
                    $.ajax({
                        url: '/eCatalogue/GetManagers',
                        type: 'GET',
                        success: function (response) {
                            if (response.success && response.data) {
                                managerDropdown.empty();
                                managerDropdown.append('<option value="">-- Select Manager --</option>');
                                
                                $.each(response.data, function (index, manager) {
                                    managerDropdown.append(
                                        $('<option></option>')
                                            .attr('value', manager.id)
                                            .text(manager.name)
                                    );
                                });
                            }
                        },
                        error: function () {
                            console.error('Failed to load managers list');
                        }
                    });
                }

                // Show/hide manager dropdown based on role selection
                userRoleDropdown.on('change', function () {
                    var selectedRole = $(this).find('option:selected').text().trim();
                    
                    if (selectedRole === 'Buyer') {
                        managerContainer.show();
                        managerDropdown.prop('required', true);
                        loadManagers();
                    } else {
                        managerContainer.hide();
                        managerDropdown.prop('required', false);
                        managerDropdown.val('');
                    }
                });

                // Trigger on page load if Buyer already selected
                if (userRoleDropdown.find('option:selected').text().trim() === 'Buyer') {
                    userRoleDropdown.trigger('change');
                }
            }
        });
    </script>
}
```

**Option B**: Add JavaScript to existing Register.cshtml via ViewLocationExpander

This is already configured in eCatalogue plugin, so just create the file above.

### Phase 6: Add Manager Registration Warning

**After successful registration**, show friendly message if manager not yet registered.

**File**: `Plugins/Nop.Plugin.SITA.Core/Events/CustomerRegisteredEventConsumer.cs`

Add this to the end of `HandleEventAsync`:

```csharp
// Check if selected manager exists
if (!string.IsNullOrEmpty(managerSelection) && int.TryParse(managerSelection, out var managerId))
{
    var manager = await _customerService.GetCustomerByIdAsync(managerId);
    
    if (manager == null)
    {
        // Manager doesn't exist yet - this shouldn't happen with dropdown,
        // but good to have validation
        await _logger.WarningAsync($"CustomerRegisteredEventConsumer: Selected manager {managerId} not found for buyer {customer.Id}");
    }
}
```

---

## Implementation Checklist

- [ ] **Phase 1**: Create 5 customer attributes in admin panel (User Role, Manager Selection, Job Title, Department, Business Unit)
- [ ] **Phase 2**: Create `CustomerRegisteredEventConsumer.cs` in SITA.Core/Events
- [ ] **Phase 3**: Register event consumer in `PluginNopStartup.cs`
- [ ] **Phase 4**: Add `GetManagers()` endpoint to ECatalogueController
- [ ] **Phase 5**: Create `Register.cshtml` override with JavaScript in eCatalogue/Views/Customer
- [ ] **Phase 6**: Test registration flow:
  - [ ] Register as Manager
  - [ ] Register as Buyer (should show manager dropdown)
  - [ ] Verify role assigned correctly
  - [ ] Verify manager relationship saved
  - [ ] Verify job details saved
- [ ] **Phase 7**: Update RouteProvider to add GetManagers route
- [ ] **Phase 8**: Add validation for manager assignment before RFQ creation

---

## Why This Approach?

### ✅ Advantages

1. **No code changes to NopCommerce core** - Uses event system
2. **Follows existing SITA patterns** - Same as RFQPublishedEventConsumer
3. **Uses existing GenericAttributes** - Matches ManagerBuyerService expectations
4. **Clean separation of concerns** - Registration logic stays in CustomerController, business logic in event consumer
5. **Testable** - Event consumer can be unit tested independently
6. **Maintainable** - All SITA registration logic in one place

### ⚠️ Alternative Approaches (NOT Recommended)

1. **Extend RegisterModel** - Would require modifying core files ❌
2. **Custom Registration Controller** - Would duplicate 1000+ lines of code ❌
3. **Store in CustomCustomerAttributesXML only** - Doesn't match existing ManagerBuyerService pattern ❌

---

## Testing Strategy

### Unit Tests
- Parse customer attributes XML correctly
- Assign correct role based on selection
- Save generic attributes properly
- Handle missing manager gracefully

### Integration Tests
1. Register as Manager → Verify "Managers" role assigned
2. Register as Buyer with Manager selection → Verify role + manager relationship
3. Register as Supplier → Verify "Suppliers" role
4. Register as Tender Office → Verify "TenderOffice" role
5. Try to create RFQ as Buyer without manager → Should show validation error

### End-to-End Test
1. Manager registers
2. Buyer registers and selects that manager
3. Buyer creates RFQ
4. Buyer submits RFQ for approval
5. Manager receives email
6. Manager approves RFQ
7. Buyer receives approval email
8. Buyer publishes RFQ

---

## Database Changes Required

**None!** ✅

Everything uses existing tables:
- `CustomerCustomerRoleMapping` - For role assignments
- `GenericAttribute` - For manager relationships and job details
- `Customer.CustomCustomerAttributesXML` - For customer attribute values

---

## Next Steps

1. ✅ Study existing registration workflow - COMPLETED
2. ⏭️ Implement Phase 1-3 (Event consumer)
3. ⏭️ Implement Phase 4-5 (AJAX manager dropdown)
4. ⏭️ Test registration flow
5. ⏭️ Update Manager Portal to show assigned buyers
6. ⏭️ Add validation in RFQ creation to check manager assignment
