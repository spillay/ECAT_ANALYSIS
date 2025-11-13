# Task 7: Manager Registration & Selection UI - Setup Guide

## ✅ Implementation Status

### Completed Components

1. **CustomerRegisteredEventConsumer** ✅
   - Location: `Plugins/Nop.Plugin.SITA.Core/Events/CustomerRegisteredEventConsumer.cs`
   - Functionality:
     - Intercepts CustomerRegisteredEvent
     - Parses Customer Attributes XML
     - Assigns role based on "User Role" selection
     - Saves manager ID, job title, department, business unit to GenericAttributes
     - Comprehensive logging for debugging

2. **Event Consumer Registration** ✅
   - Location: `Plugins/Nop.Plugin.SITA.Core/Infrastructure/PluginNopStartup.cs`
   - Added: `services.AddScoped<IConsumer<CustomerRegisteredEvent>, CustomerRegisteredEventConsumer>();`

3. **GetManagers API Endpoint** ✅
   - Location: `Plugins/Nop.Plugin.SITA.eCatalogue/Controllers/ECatalogueController.cs`
   - Route: `/eCatalogue/GetManagers`
   - Returns: JSON list of all managers with ID and name
   - Includes error handling and logging

4. **GetManagers Route** ✅
   - Location: `Plugins/Nop.Plugin.SITA.eCatalogue/Infrastructure/RouteProvider.cs`
   - Pattern: `eCatalogue/GetManagers`

5. **Register.cshtml Override** ✅
   - Location: `Plugins/Nop.Plugin.SITA.eCatalogue/Views/Customer/Register.cshtml`
   - Features:
     - Complete registration form with all standard fields
     - JavaScript to dynamically show/hide manager dropdown based on role selection
     - AJAX call to load managers when "Buyer" role selected
     - Console logging for debugging
     - Automatic selection handling

---

## 📋 Admin Setup Required

### Prerequisites
Before creating customer attributes, ensure the **"Managers"** role exists in the system:

#### Create "Managers" Role (If Not Exists)
1. Navigate to: **Customers → Customer roles**
2. Click **Add new**
3. Fill in:
   - **Name**: `Managers`
   - **System name**: `Managers`
   - **Active**: ☑ Yes
4. Click **Save**

**Note**: The other roles (Buyers, Suppliers, TenderOffice) should already exist from previous implementations.

---

### Create Customer Attributes

You need to create **5 Customer Attributes** in the NopCommerce admin panel before testing.

#### Step-by-Step Instructions

1. **Login to Admin Panel**
   - Navigate to: `http://localhost:15536/admin` (or your admin URL)
   - Login with admin credentials

2. **Navigate to Customer Attributes**
   - Go to: **Configuration → Settings → Customer Settings**
   - Click on **Customer Form Fields** tab
   - Scroll to **Custom customer attributes** section
   - Click **Add new**

---

### Customer Attribute #1: User Role

**When you click "Add new", you'll see a form. Fill it in as follows:**

| Form Field | What to Enter |
|------------|---------------|
| **Name*** | `User Role` |
| **Required** | ☑ Check this box |
| **Control type** | Select: `Drop-down list` from dropdown |
| **Display order** | `1` |

**BEFORE clicking Save, scroll down on the same page to find "Values" section:**

Click the **"Add a new value"** button and fill in each value:

**Value 1:**
- **Name**: `Buyer`
- **Display order**: `1`
- **Is pre-selected**: ☐ Leave unchecked

**Value 2:**
- **Name**: `Manager`
- **Display order**: `2`
- **Is pre-selected**: ☐ Leave unchecked

**Value 3:**
- **Name**: `Supplier`
- **Display order**: `3`
- **Is pre-selected**: ☐ Leave unchecked

**Value 4:**
- **Name**: `Tender Office Staff`
- **Display order**: `4`
- **Is pre-selected**: ☐ Leave unchecked

**Important**: After adding all 4 values, click "Save" button at the top of the page to save the entire attribute with its values.

---

### Customer Attribute #2: Manager Selection

| Form Field | What to Enter |
|------------|---------------|
| **Name*** | `Manager Selection` |
| **Required** | ☐ Leave unchecked *(will be required conditionally via JavaScript)* |
| **Control type** | Select: `Drop-down list` from dropdown |
| **Display order** | `2` |

**Predefined Values**:
- **DO NOT ADD ANY VALUES** - This dropdown will be populated dynamically via AJAX when the page loads

**Note**: This field will only show when "Buyer" is selected as the User Role. Click "Save" button after filling the form.

---

### Customer Attribute #3: Job Title

| Form Field | What to Enter |
|------------|---------------|
| **Name*** | `Job Title` |
| **Required** | ☑ Check this box |
| **Control type** | Select: `Textbox` from dropdown |
| **Display order** | `3` |

Click "Save" button after filling the form.

---

### Customer Attribute #4: Department

| Form Field | What to Enter |
|------------|---------------|
| **Name*** | `Department` |
| **Required** | ☑ Check this box |
| **Control type** | Select: `Textbox` from dropdown |
| **Display order** | `4` |

Click "Save" button after filling the form.

---

### Customer Attribute #5: Business Unit

| Form Field | What to Enter |
|------------|---------------|
| **Name*** | `Business Unit` |
| **Required** | ☑ Check this box |
| **Control type** | Select: `Textbox` from dropdown |
| **Display order** | `5` |

Click "Save" button after filling the form.

---

## 🧪 Testing Procedure

### Prerequisites
1. Ensure all 5 customer attributes are created in admin panel
2. Build and run the solution
3. Have at least one Manager user already registered (for testing buyer registration)

### Test Case 1: Register as Manager

1. Navigate to registration page: `/register`
2. Fill in standard fields (Email, Password, etc.)
3. In **Account Options** section, select **"Manager"** from **User Role** dropdown
4. **Verify**: Manager Selection dropdown should NOT appear
5. Fill in:
   - Job Title: e.g., "Senior Manager"
   - Department: e.g., "Procurement"
   - Business Unit: e.g., "Operations"
6. Complete registration
7. **Expected Result**:
   - Registration succeeds
   - User assigned "Managers" role
   - Job details saved
   - Check logs: Should see "Assigned role 'Managers' to customer X"

### Test Case 2: Register as Buyer

1. Navigate to registration page: `/register`
2. Fill in standard fields (Email, Password, etc.)
3. In **Account Options** section, select **"Buyer"** from **User Role** dropdown
4. **Verify**: Manager Selection dropdown should appear automatically
5. **Verify**: Dropdown populated with list of managers (check console for AJAX logs)
6. Select a manager from dropdown
7. Fill in:
   - Job Title: e.g., "Buyer Specialist"
   - Department: e.g., "Procurement"
   - Business Unit: e.g., "Operations"
8. Complete registration
9. **Expected Result**:
   - Registration succeeds
   - User assigned "Buyers" role
   - Manager relationship saved
   - Job details saved
   - Check logs: Should see "Assigned manager X to buyer Y"

### Test Case 3: Register as Supplier

1. Navigate to registration page: `/register`
2. Fill in standard fields (Email, Password, etc.)
3. In **Account Options** section, select **"Supplier"** from **User Role** dropdown
4. **Verify**: Manager Selection dropdown should NOT appear
5. Fill in job details
6. Complete registration
7. **Expected Result**:
   - Registration succeeds
   - User assigned "Suppliers" role

### Test Case 4: Register as Tender Office Staff

1. Navigate to registration page: `/register`
2. Fill in standard fields (Email, Password, etc.)
3. In **Account Options** section, select **"Tender Office Staff"** from **User Role** dropdown
4. **Verify**: Manager Selection dropdown should NOT appear
5. Fill in job details
6. Complete registration
7. **Expected Result**:
   - Registration succeeds
   - User assigned "TenderOffice" role

---

## 🐛 Debugging

### Check Application Logs

**Location**: `App_Data/Logs/` (or configured log location)

**Look for**:
```
CustomerRegisteredEventConsumer: Processing customer X - Role: 'Buyer', Manager: '5', Job: 'Buyer Specialist', Dept: 'Procurement', BU: 'Operations'
CustomerRegisteredEventConsumer: Assigned role 'Buyers' to customer X
CustomerRegisteredEventConsumer: Assigned manager 5 to buyer X
CustomerRegisteredEventConsumer: Saved job title 'Buyer Specialist' for customer X
CustomerRegisteredEventConsumer: Saved department 'Procurement' for customer X
CustomerRegisteredEventConsumer: Saved business unit 'Operations' for customer X
CustomerRegisteredEventConsumer: Successfully processed registration for customer X with role 'Buyer'
```

### Check Browser Console

**Open Developer Tools (F12) → Console**

**Look for**:
```
SITA Registration: Initializing manager selection...
Found customer attribute: User Role ID: customer_attribute_1
Found customer attribute: Manager Selection ID: customer_attribute_2
User Role dropdown found: customer_attribute_1
Manager Selection dropdown found: customer_attribute_2
SITA Registration: Both dropdowns found, setting up functionality...
Initial role selection: Buyer
Role changed to: Buyer
Showing manager dropdown for Buyer role
Loading managers list...
Managers response: {success: true, data: Array(3)}
Loaded 3 managers
```

### Verify Database Records

**After registration, check**:

1. **Customer assigned correct role**:
```sql
SELECT c.Id, c.Email, cr.Name as Role
FROM Customer c
JOIN Customer_CustomerRole_Mapping ccrm ON c.Id = ccrm.Customer_Id
JOIN CustomerRole cr ON ccrm.CustomerRole_Id = cr.Id
WHERE c.Email = 'test@example.com'
```

2. **Manager relationship saved** (for buyers):
```sql
SELECT *
FROM GenericAttribute
WHERE EntityId = [CustomerId]
AND KeyGroup = 'Customer'
AND [Key] = 'ManagerId'
```

3. **Job details saved**:
```sql
SELECT *
FROM GenericAttribute
WHERE EntityId = [CustomerId]
AND KeyGroup = 'Customer'
AND [Key] IN ('JobTitle', 'Department', 'BusinessUnit')
```

---

## 🔧 Troubleshooting

### Issue: Manager Selection dropdown not appearing

**Possible Causes**:
1. Customer attributes not created in admin panel
2. Attribute names don't match exactly ("User Role", "Manager Selection")
3. JavaScript console shows errors

**Solution**:
1. Check admin panel → Customer Settings → Customer Form Fields
2. Verify attribute names are exact matches (case-sensitive in search)
3. Check browser console for JavaScript errors
4. Clear browser cache

### Issue: Manager dropdown is empty

**Possible Causes**:
1. No managers registered yet
2. AJAX endpoint not responding
3. Route not registered correctly

**Solution**:
1. Register at least one manager first
2. Check browser console for AJAX errors
3. Test endpoint directly: `/eCatalogue/GetManagers` (should return JSON)
4. Check application logs for "GetManagers" errors
5. Rebuild solution and restart application

### Issue: Role not assigned after registration

**Possible Causes**:
1. Event consumer not registered
2. Role doesn't exist in database
3. Attribute value doesn't match role name mapping

**Solution**:
1. Verify `PluginNopStartup.cs` has event consumer registration
2. **Create "Managers" role if it doesn't exist** (see Prerequisites section above)
3. Check database for roles: `SELECT * FROM CustomerRole WHERE Name IN ('Buyers', 'Managers', 'Suppliers', 'TenderOffice')`
4. Verify attribute values match: "Buyer" → "Buyers", "Manager" → "Managers", etc.
5. Check application logs for warnings

### Issue: Manager relationship not saved

**Possible Causes**:
1. Manager ID not parsed correctly
2. GenericAttribute service not working
3. Customer attribute XML format incorrect

**Solution**:
1. Check logs for "Assigned manager X to buyer Y"
2. Check logs for XML parsing errors
3. View customer's CustomCustomerAttributesXML field in database
4. Verify it contains `<CustomerAttribute><Name>Manager Selection</Name><Value>5</Value></CustomerAttribute>`

---

## 📊 Verification Checklist

After implementation and testing, verify:

- [ ] All 5 customer attributes created in admin panel
- [ ] Customer attributes visible on registration page
- [ ] User Role dropdown shows 4 options
- [ ] Selecting "Buyer" shows Manager Selection dropdown
- [ ] Manager dropdown populates with existing managers
- [ ] Selecting other roles hides Manager dropdown
- [ ] Registration succeeds for all role types
- [ ] Correct role assigned in database
- [ ] Manager relationship saved for buyers
- [ ] Job details saved for all users
- [ ] Application logs show successful processing
- [ ] Browser console shows no JavaScript errors
- [ ] Buyer can create RFQ after registration
- [ ] Buyer can submit RFQ to assigned manager for approval
- [ ] Manager receives approval notification

---

## 🚀 Next Steps

Once Task 7 is complete and tested:

1. **Task 8**: Implement Reporting Features
   - RFQ status reports with PDF/Excel/CSV export
   - Date range filters
   - Final evaluation reports
   - Spend reports

2. **Task 9**: Add Business Rule Validations
   - Validate manager assignment before RFQ submission
   - One RFQ at a time enforcement
   - Publication date expiry validation
   - Edit restrictions based on status

3. **Task 10**: Integration Testing & Bug Fixes
   - End-to-end testing of complete approval workflow
   - Performance testing with multiple users
   - Security testing
   - Final bug fixes and optimization

---

## 📝 Notes

- **Only "Managers" role is new** - Buyers, Suppliers, and TenderOffice roles already existed before this feature
- Customer Attributes System is built into NopCommerce - no database changes needed
- GenericAttributes pattern already used throughout SITA plugins
- Event consumer pattern follows existing RFQPublishedEventConsumer
- All code follows NopCommerce and SITA coding standards
- Comprehensive logging added for production debugging
- JavaScript includes console logging for development debugging

## 🔑 Key Implementation Points

- **Managers Role**: This is the only NEW customer role added for the approval workflow feature
- **Existing Roles**: Buyers, Suppliers, TenderOffice roles were already part of the SITA system
- **Customer Attributes**: All 5 custom attributes (User Role, Manager Selection, Job Title, Department, Business Unit) are NEW
- **Event Consumer**: New component that processes registration and assigns roles automatically
- **Manager Selection**: Dynamic dropdown that only appears for Buyers during registration
