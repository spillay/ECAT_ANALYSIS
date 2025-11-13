# Manager Portal Workflow Testing Guide

## 🧪 Testing Overview

This guide covers testing the complete manager portal workflow from registration to RFQ publication.

## 🔧 Prerequisites

1. **Build and Run the Application**
   ```powershell
   cd c:\PurpleWire\nopCommerce_4.80.8_Sourcev1\src
   dotnet build
   dotnet run --project Presentation/Nop.Web/Nop.Web.csproj
   ```

2. **Database Setup**
   - Ensure the manager-buyer relationship tables exist
   - Populate with test data (managers and buyers)

## 📋 Testing Scenarios

### 1. Manager Registration Testing

**Test Steps:**
1. Navigate to `/Customer/Register?manager=true`
2. Fill out manager registration form
3. Verify manager role assignment
4. Check database for manager entry

**Expected Results:**
- Manager successfully registered
- Assigned to "Managers" role
- Can access manager portal

### 2. Buyer Registration with Manager Selection

**Test Steps:**
1. Navigate to `/Customer/Register`
2. Fill out buyer registration form
3. Enter company/department
4. Select a manager from the list
5. Complete registration

**Expected Results:**
- Manager selection component appears
- Shows managers from same department
- Buyer-manager relationship created in database

### 3. RFQ Creation and Submission Workflow

**Test Steps:**
1. Login as buyer
2. Create new RFQ cart
3. Add items to cart
4. Test button state progression:
   - **Save RFQ** → Status: Draft
   - **Submit for Approval** → Status: PendingApproval
   - Verify manager can see pending RFQ

**Expected Results:**
- Button states change correctly
- RFQ status updates in database
- Manager receives notification (if implemented)

### 4. Manager Approval Testing

**Test Steps:**
1. Login as manager
2. Navigate to Manager Portal Dashboard
3. Filter pending RFQs
4. Test approval actions:
   - **Approve RFQ** → Status: Approved
   - **Reject RFQ** → Status: Rejected (with reason)

**Expected Results:**
- Server-side redirects work
- Notifications display correctly
- RFQ status updates properly
- Buyer can see approved/rejected status

### 5. RFQ Publication Testing

**Test Steps:**
1. As buyer with approved RFQ
2. Set publication date (future date)
3. Set closing date (after publication)
4. Publish RFQ

**Expected Results:**
- Date validation works
- RFQ becomes visible to suppliers
- Status changes to Published

## 🛠️ Manual Testing Checklist

### User Interface Testing

- [ ] **Dashboard loads properly**
  - Statistics display correctly
  - Filter forms work
  - No JavaScript errors in console

- [ ] **Server-side forms function**
  - Approval/rejection forms submit
  - CSRF tokens included
  - Proper redirects after actions

- [ ] **JavaScript enhancements work**
  - Confirmation dialogs appear
  - Date validation functions
  - Form enhancements active

### Database Testing

- [ ] **Manager-buyer relationships (using existing Customer table)**
  ```sql
  -- Check manager assignments in Customer.AdminComment
  SELECT Id, Username, Email, Company, AdminComment 
  FROM Customer 
  WHERE AdminComment LIKE '%AssignedManagerId:%';
  ```

- [ ] **Manager role assignments**
  ```sql
  -- Check customers with Manager role
  SELECT c.Id, c.Username, c.Email, c.Company
  FROM Customer c
  INNER JOIN Customer_CustomerRole_Mapping cm ON c.Id = cm.Customer_Id
  INNER JOIN CustomerRole cr ON cm.CustomerRole_Id = cr.Id
  WHERE cr.SystemName = 'Managers';
  ```

- [ ] **RFQ status updates using existing enum values**
  ```sql
  -- Check RFQ status progression (uses RfqStatus enum)
  SELECT Id, Title, Status, SubmittedToManagerId, ApprovedByManagerId, ApprovalDateUtc,
         CASE Status 
           WHEN 10 THEN 'Draft'
           WHEN 15 THEN 'PendingApproval' 
           WHEN 20 THEN 'Prepared'
           WHEN 25 THEN 'Rejected'
           WHEN 30 THEN 'Published'
           WHEN 100 THEN 'Saved'
           WHEN 110 THEN 'Edited'
           ELSE 'Unknown'
         END as StatusText
  FROM RFQs 
  WHERE SubmittedToManagerId IS NOT NULL;
  ```

### Permission Testing

- [ ] **Manager access control**
  - Can only approve assigned RFQs
  - Cannot access other managers' RFQs
  - Proper error messages for unauthorized access

- [ ] **Buyer restrictions**
  - Cannot edit RFQs pending approval
  - Cannot publish without approval
  - Proper validation messages

## 🔍 Debugging Tips

### Common Issues and Solutions

1. **JavaScript Not Loading**
   ```html
   <!-- Check script references in views -->
   @section Scripts {
       <script src="~/Plugins/SITA.ManagerPortal/Content/js/manager-portal-dashboard.js"></script>
   }
   ```

2. **Forms Not Submitting**
   - Check CSRF token inclusion
   - Verify controller action methods
   - Check routing configuration

3. **Manager Selection Not Working**
   - Verify ViewComponent registration
   - Check dependency injection setup
   - Test AJAX endpoints

### Browser Developer Tools

1. **Console Tab**: Check for JavaScript errors
2. **Network Tab**: Monitor AJAX requests
3. **Elements Tab**: Verify form structure and hidden fields

## 📊 Test Data Setup

### Sample Manager Data
```sql
INSERT INTO Customers (Username, Email, FirstName, LastName, Company, Active)
VALUES 
('manager1', 'manager1@company.com', 'John', 'Manager', 'IT Department', 1),
('manager2', 'manager2@company.com', 'Jane', 'Smith', 'Finance Department', 1);
```

### Sample Buyer Data
```sql
INSERT INTO Customers (Username, Email, FirstName, LastName, Company, Active)
VALUES 
('buyer1', 'buyer1@company.com', 'Bob', 'Buyer', 'IT Department', 1),
('buyer2', 'buyer2@company.com', 'Alice', 'Johnson', 'Finance Department', 1);
```

## 🚨 Error Scenarios to Test

### Validation Testing

1. **Date Validation**
   - Try setting publication date in past
   - Set closing date before publication date
   - Verify error messages appear

2. **Manager Assignment**
   - Submit RFQ without manager assigned
   - Verify appropriate error message

3. **Permission Violations**
   - Try to approve RFQ not assigned to manager
   - Access manager portal as regular user

### Edge Cases

1. **No Managers in Department**
   - Register buyer in department with no managers
   - Verify appropriate message displays

2. **Multiple Managers**
   - Department with multiple managers
   - Verify selection interface works

3. **Manager Deletion**
   - What happens when assigned manager is deleted
   - Test fallback behavior

## 📈 Performance Testing

### Load Testing Areas

1. **Manager Dashboard**
   - Large number of pending RFQs
   - Multiple filter combinations
   - Pagination performance

2. **RFQ List Rendering**
   - Server-side vs client-side performance
   - Database query optimization

## 🔄 Automated Testing Suggestions

### Unit Tests to Create

1. **Controller Tests**
   ```csharp
   [Test]
   public async Task Approve_ValidRFQ_RedirectsWithSuccess()
   {
       // Test approval action
   }
   ```

2. **Service Tests**
   ```csharp
   [Test]
   public async Task AssignManagerToBuyer_ValidData_CreatesAssignment()
   {
       // Test manager assignment
   }
   ```

3. **Integration Tests**
   ```csharp
   [Test]
   public async Task ManagerPortal_EndToEndWorkflow_CompletesSuccessfully()
   {
       // Test complete workflow
   }
   ```

## 📝 Testing Checklist Summary

- [ ] Manager registration works
- [ ] Buyer registration with manager selection
- [ ] RFQ creation and status progression
- [ ] Manager approval/rejection process
- [ ] Publication workflow with date validation
- [ ] Server-side forms and redirects
- [ ] JavaScript enhancements (optional)
- [ ] Permission and security testing
- [ ] Error handling and validation
- [ ] Database integrity checks

## 🎯 Success Criteria

The workflow is working correctly when:
1. Users can register and be assigned appropriate roles
2. Buyers can link to managers during registration
3. RFQ status progresses through all states correctly
4. Managers can approve/reject only their assigned RFQs
5. Server-side forms work without JavaScript
6. JavaScript enhancements improve user experience
7. All validation rules are enforced
8. Error messages are clear and helpful

Run through these tests systematically to ensure the complete workflow functions as expected!