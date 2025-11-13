# RFQ Status System Reference

## 🔄 **Existing RfqStatus Enum Values**

The system uses an existing `RfqStatus` enum with these values:

| Enum Value | Number | Description | Manager Portal Usage |
|------------|--------|-------------|---------------------|
| `Draft` | 10 | RFQ being created | Initial state, not yet saved |
| `PendingApproval` | 15 | Submitted to manager | **Manager can approve/reject** |
| `Prepared` | 20 | Manager approved | **Ready for publication** |
| `Rejected` | 25 | Manager rejected | Buyer can edit and resubmit |
| `Published` | 30 | Live for suppliers | Cannot be edited |
| `PendingEvaluation` | 40 | Closed, awaiting eval | Post-publication workflow |
| `EvaluationInProgress` | 50 | Being evaluated | Evaluation phase |
| `Evaluated` | 60 | Evaluation complete | Ready for award |
| `Canceled` | 70 | Canceled by buyer | Terminated |
| `Closed` | 80 | Closed without award | Completed without selection |
| `Awarded` | 90 | Awarded to supplier | Final successful state |
| `Saved` | 100 | Saved without checkout | **Can submit for approval** |
| `Edited` | 110 | Modified saved RFQ | **Can resubmit for approval** |

## 🎯 **Manager Portal Workflow**

### **Primary States for Manager Approval:**

1. **Saved (100)** or **Edited (110)**
   - Buyer has saved RFQ
   - Can submit for approval if manager assigned
   - Button: "Submit for Approval"

2. **PendingApproval (15)**
   - Submitted to manager
   - Manager can approve or reject
   - Buyer cannot edit
   - Button: "Pending Manager Approval" (disabled)

3. **Prepared (20)**
   - Manager approved
   - Ready for publication
   - Button: "Publish RFQ"

4. **Rejected (25)**
   - Manager rejected with reason
   - Buyer can edit and resubmit
   - Button: "Edit and Resubmit"

5. **Published (30)**
   - Live RFQ accepting bids
   - Cannot be edited
   - Button: "RFQ Published" (disabled)

## 🔧 **Database Integration**

### **Existing Table Structure:**
```sql
-- RFQs table uses Status column with enum values
SELECT Id, Title, Status, SubmittedToManagerId, ApprovedByManagerId 
FROM RFQs;
```

### **Additional Columns Added:**
- `SubmittedToManagerId` - Which manager to approve
- `ApprovedByManagerId` - Which manager approved/rejected  
- `ApprovalComments` - Rejection reason or approval notes
- `ApprovalDateUtc` - When approval/rejection occurred

### **Manager-Buyer Relationships:**
```sql
-- Stored in Customer.AdminComment field
-- Format: "AssignedManagerId:123"
SELECT Id, Username, Email, Company, AdminComment 
FROM Customer 
WHERE AdminComment LIKE '%AssignedManagerId:%';
```

## 🧪 **Testing the Workflow**

### **Status Progression Testing:**
1. Create RFQ → Status: Draft (10)
2. Save RFQ → Status: Saved (100)  
3. Submit for Approval → Status: PendingApproval (15)
4. Manager Approves → Status: Prepared (20)
5. Publish RFQ → Status: Published (30)

### **Rejection Flow Testing:**
1. Manager Rejects → Status: Rejected (25)
2. Buyer Edits → Status: Edited (110)
3. Resubmit for Approval → Status: PendingApproval (15)

### **Verification Queries:**
```sql
-- Check current RFQ states
SELECT Id, Title, Status,
       CASE Status 
         WHEN 10 THEN 'Draft'
         WHEN 15 THEN 'PendingApproval'
         WHEN 20 THEN 'Prepared' 
         WHEN 25 THEN 'Rejected'
         WHEN 30 THEN 'Published'
         WHEN 100 THEN 'Saved'
         WHEN 110 THEN 'Edited'
         ELSE 'Other'
       END as StatusText,
       SubmittedToManagerId,
       ApprovedByManagerId,
       ApprovalComments
FROM RFQs
ORDER BY Id DESC;
```

## ⚡ **Key Points**

- ✅ **Uses existing enum** - No new status system needed
- ✅ **Leverages existing tables** - Minimal database changes
- ✅ **Follows nopCommerce patterns** - Standard approach
- ✅ **Backward compatible** - Won't break existing RFQ functionality
- ✅ **Manager approval layer** - Fits between Saved and Published states

This approach integrates seamlessly with the existing SITA RFQ system while adding the manager approval workflow!