using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.ManagerPortal.Models;
using Nop.Services.Customers;
using Nop.Services.Directory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ManagerPortal.Controllers
{
    public class ManagerPortalController : Controller
    {
        private readonly IRfqApprovalService _rfqApprovalService;
        private readonly IRfqService _rfqService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly IStateProvinceService _stateProvinceService;

        public ManagerPortalController(
       IRfqApprovalService rfqApprovalService,
      IRfqService rfqService,
            ICustomerService customerService,
    IWorkContext workContext,
      IStateProvinceService stateProvinceService)
        {
            _rfqApprovalService = rfqApprovalService;
            _rfqService = rfqService;
            _customerService = customerService;
            _workContext = workContext;
      _stateProvinceService = stateProvinceService;
        }

        public virtual async Task<IActionResult> Index()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
         r.SystemName == "Managers" || r.Name == "Managers" ||
             r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

        // Get pending RFQs for THIS manager only
            var pendingRfqs = await _rfqApprovalService.GetPendingApprovalsForManagerAsync(currentCustomer.Id);

            var model = new ManagerDashboardModel
 {
         ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
         TotalPendingCount = pendingRfqs.Count, // Count only RFQs assigned to this manager
         PendingRFQs = new List<ManagerRfqItemModel>() // Empty list - don't show RFQs on dashboard
 };

            return View(model);
     }

        public virtual async Task<IActionResult> PendingApprovals()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
              r.SystemName == "Managers" || r.Name == "Managers" ||
                r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

            // Get pending RFQs submitted to THIS manager
            var pendingRfqs = await _rfqApprovalService.GetPendingApprovalsForManagerAsync(currentCustomer.Id);

            var model = new PendingApprovalListModel
            {
                ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
                RFQs = new List<PendingApprovalRfqModel>()
            };

            foreach (var rfq in pendingRfqs)
            {
                var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
                var daysPending = rfq.SubmittedForApprovalOnUtc.HasValue
                ? (DateTime.UtcNow - rfq.SubmittedForApprovalOnUtc.Value).Days
                    : 0;

                string urgencyLevel = daysPending > 7 ? "URGENT - Over 7 days" :
             daysPending > 5 ? "HIGH - Over 5 days" :
        daysPending > 3 ? "MEDIUM - Over 3 days" :
           "NORMAL";

                model.RFQs.Add(new PendingApprovalRfqModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
                    Title = rfq.Title,
                    Description = rfq.Description,
                    Department = rfq.Department,
                    Status = rfq.Status,
                    StatusText = "Pending Approval",
                    BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
                    BuyerEmail = buyer?.Email ?? "",
                    BuyerCompany = buyer?.Company ?? "",
                    SubmittedForApprovalOnUtc = rfq.SubmittedForApprovalOnUtc ?? DateTime.UtcNow,
                    DaysPending = daysPending,
                    UrgencyLevel = urgencyLevel,
                    PublicationDateUtc = rfq.PublicationDateUtc,
                    ClosingDateUtc = rfq.ClosingDateUtc,
                    ValidityPeriod = rfq.ValidityPeriod,
                    CreatedOnUtc = rfq.CreatedOnUtc
                });
            }

            model.TotalCount = model.RFQs.Count;
            model.UrgentCount = model.RFQs.Count(r => r.UrgencyLevel.Contains("URGENT"));
            model.HighCount = model.RFQs.Count(r => r.UrgencyLevel.Contains("HIGH"));
            model.MediumCount = model.RFQs.Count(r => r.UrgencyLevel.Contains("MEDIUM"));
            model.NormalCount = model.RFQs.Count(r => r.UrgencyLevel == "NORMAL");

            return View(model);
        }

        public virtual async Task<IActionResult> ApprovedRFQs()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
                r.SystemName == "Managers" || r.Name == "Managers" ||
               r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

            // Get approved RFQs (Status = Prepared, approved by this manager)
            var approvedRfqs = await _rfqApprovalService.GetApprovedRfqsForManagerAsync(currentCustomer.Id);

            var model = new RfqListModel
            {
                ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
                PageTitle = "Approved RFQs",
                PageDescription = "RFQs that you have approved and are ready to be published",
                RFQs = new List<RfqItemModel>()
            };

            foreach (var rfq in approvedRfqs)
            {
                var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
                var daysApproved = rfq.ApprovedOnUtc.HasValue
                   ? (DateTime.UtcNow - rfq.ApprovedOnUtc.Value).Days
              : 0;

                model.RFQs.Add(new RfqItemModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
                    Title = rfq.Title,
                    Description = rfq.Description,
                    Department = rfq.Department,
                    Status = rfq.Status,
                    StatusText = "Approved (Prepared)",
                    BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
                    BuyerEmail = buyer?.Email ?? "",
                    BuyerCompany = buyer?.Company ?? "",
                    ApprovedOnUtc = rfq.ApprovedOnUtc,
                    DaysApproved = daysApproved,
                    PublicationDateUtc = rfq.PublicationDateUtc,
                    ClosingDateUtc = rfq.ClosingDateUtc,
                    ValidityPeriod = rfq.ValidityPeriod,
                    CreatedOnUtc = rfq.CreatedOnUtc
                });
            }

            model.TotalCount = model.RFQs.Count;

            return View(model);
        }

        public virtual async Task<IActionResult> PublishedRFQs()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
              r.SystemName == "Managers" || r.Name == "Managers" ||
           r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

            // Get published RFQs (Status = Published, approved by this manager)
            var publishedRfqs = await _rfqApprovalService.GetPublishedRfqsForManagerAsync(currentCustomer.Id);

            var model = new RfqListModel
            {
                ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
                PageTitle = "Published RFQs",
                PageDescription = "RFQs that have been published and are accepting supplier bids",
                RFQs = new List<RfqItemModel>()
            };

            foreach (var rfq in publishedRfqs)
            {
                var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
                var daysPublished = rfq.PublishedOnUtc.HasValue
               ? (DateTime.UtcNow - rfq.PublishedOnUtc.Value).Days
        : 0;

                var daysUntilClosing = rfq.ClosingDateUtc.HasValue
                  ? (rfq.ClosingDateUtc.Value - DateTime.UtcNow).Days
                     : 0;

                model.RFQs.Add(new RfqItemModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
                    Title = rfq.Title,
                    Description = rfq.Description,
                    Department = rfq.Department,
                    Status = rfq.Status,
                    StatusText = "Published",
                    BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
                    BuyerEmail = buyer?.Email ?? "",
                    BuyerCompany = buyer?.Company ?? "",
                    PublishedOnUtc = rfq.PublishedOnUtc,
                    DaysPublished = daysPublished,
                    DaysUntilClosing = daysUntilClosing,
                    PublicationDateUtc = rfq.PublicationDateUtc,
                    ClosingDateUtc = rfq.ClosingDateUtc,
                    ValidityPeriod = rfq.ValidityPeriod,
                    CreatedOnUtc = rfq.CreatedOnUtc
                });
            }

            model.TotalCount = model.RFQs.Count;

            return View(model);
        }

        public virtual async Task<IActionResult> RejectedRFQs()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
           r.SystemName == "Managers" || r.Name == "Managers" ||
         r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

            // Get rejected RFQs (Status = Rejected, rejected by this manager)
            var rejectedRfqs = await _rfqApprovalService.GetRejectedRfqsForManagerAsync(currentCustomer.Id);

            var model = new RfqListModel
            {
                ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
                PageTitle = "Rejected RFQs",
                PageDescription = "RFQs that you have rejected",
                RFQs = new List<RfqItemModel>()
            };

            foreach (var rfq in rejectedRfqs)
            {
                var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
                var daysRejected = rfq.RejectedOnUtc.HasValue
                 ? (DateTime.UtcNow - rfq.RejectedOnUtc.Value).Days
                   : 0;

                model.RFQs.Add(new RfqItemModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
                    Title = rfq.Title,
                    Description = rfq.Description,
                    Department = rfq.Department,
                    Status = rfq.Status,
                    StatusText = "Rejected",
                    BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
                    BuyerEmail = buyer?.Email ?? "",
                    BuyerCompany = buyer?.Company ?? "",
                    RejectedOnUtc = rfq.RejectedOnUtc,
                    DaysRejected = daysRejected,
                    RejectionReason = rfq.RejectionReason,
                    PublicationDateUtc = rfq.PublicationDateUtc,
                    ClosingDateUtc = rfq.ClosingDateUtc,
                    ValidityPeriod = rfq.ValidityPeriod,
                    CreatedOnUtc = rfq.CreatedOnUtc
                });
            }

            model.TotalCount = model.RFQs.Count;

            return View(model);
        }

        public virtual async Task<IActionResult> CancelledRFQs()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
            var isManager = customerRoles.Any(r =>
                r.SystemName == "Managers" || r.Name == "Managers" ||
           r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (!isManager)
                return Challenge();

            // Get cancelled RFQs (Status = Canceled, approved by this manager originally)
            var cancelledRfqs = await _rfqApprovalService.GetCancelledRfqsForManagerAsync(currentCustomer.Id);

            var model = new RfqListModel
            {
                ManagerName = $"{currentCustomer.FirstName} {currentCustomer.LastName}".Trim(),
                PageTitle = "Cancelled RFQs",
                PageDescription = "RFQs that have been cancelled",
                RFQs = new List<RfqItemModel>()
            };

            foreach (var rfq in cancelledRfqs)
            {
                var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
                var daysCancelled = rfq.CancelledDateUtc.HasValue
              ? (DateTime.UtcNow - rfq.CancelledDateUtc.Value).Days
            : 0;

                model.RFQs.Add(new RfqItemModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
                    Title = rfq.Title,
                    Description = rfq.Description,
                    Department = rfq.Department,
                    Status = rfq.Status,
                    StatusText = "Cancelled",
                    BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
                    BuyerEmail = buyer?.Email ?? "",
                    BuyerCompany = buyer?.Company ?? "",
                    CancelledDateUtc = rfq.CancelledDateUtc,
                    DaysCancelled = daysCancelled,
                    PublicationDateUtc = rfq.PublicationDateUtc,
                    ClosingDateUtc = rfq.ClosingDateUtc,
                    ValidityPeriod = rfq.ValidityPeriod,
                    CreatedOnUtc = rfq.CreatedOnUtc
                });
            }

            model.TotalCount = model.RFQs.Count;

            return View(model);
        }

        /// <summary>
        /// Approve an RFQ
        /// </summary>
        [HttpPost]
   public virtual async Task<IActionResult> Approve(int id)
        {
            try
    {
         var currentCustomer = await _workContext.GetCurrentCustomerAsync();
      var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
    var isManager = customerRoles.Any(r =>
                    r.SystemName == "Managers" || r.Name == "Managers" ||
 r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

    if (!isManager)
   return Json(new { success = false, message = "Unauthorized access." });

                // Approve the RFQ
        var result = await _rfqApprovalService.ApproveRfqAsync(id, currentCustomer.Id);

      if (result.Success)
          {
        return Json(new { success = true, message = "RFQ approved successfully!" });
   }
  else
         {
        return Json(new { success = false, message = result.ErrorMessage });
          }
   }
   catch (Exception ex)
         {
   return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
     }

        /// <summary>
        /// Reject an RFQ
     /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> Reject(int rfqId, string rejectionReason)
   {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
        var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
   var isManager = customerRoles.Any(r =>
    r.SystemName == "Managers" || r.Name == "Managers" ||
     r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

    if (!isManager)
           return Json(new { success = false, message = "Unauthorized access." });

          if (string.IsNullOrWhiteSpace(rejectionReason))
   {
             return Json(new { success = false, message = "Rejection reason is required." });
    }

             // Reject the RFQ
       var result = await _rfqApprovalService.RejectRfqAsync(rfqId, currentCustomer.Id, rejectionReason);

          if (result.Success)
         {
                    return Json(new { success = true, message = "RFQ rejected successfully!" });
    }
        else
         {
                    return Json(new { success = false, message = result.ErrorMessage });
        }
         }
            catch (Exception ex)
  {
            return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
      }
        }

    /// <summary>
        /// View RFQ details
        /// </summary>
  public virtual async Task<IActionResult> ViewRFQ(int id)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
          var customerRoles = await _customerService.GetCustomerRolesAsync(currentCustomer);
      var isManager = customerRoles.Any(r =>
    r.SystemName == "Managers" || r.Name == "Managers" ||
            r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

 if (!isManager)
    return Challenge();

     var rfq = await _rfqService.GetRfqByIdAsync(id);
      if (rfq == null)
         return NotFound();

     // Get buyer information
            var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
         var daysPending = rfq.SubmittedForApprovalOnUtc.HasValue
      ? (DateTime.UtcNow - rfq.SubmittedForApprovalOnUtc.Value).Days
         : 0;

            // Get province name
      string provinceName = null;
     if (rfq.ProvinceId > 0)
       {
      var province = await _stateProvinceService.GetStateProvinceByIdAsync(rfq.ProvinceId);
  provinceName = province?.Name;
   }

      // Determine if current manager can approve/reject
          var canApprove = rfq.Status == RfqStatus.PendingApproval;
         var canReject = rfq.Status == RfqStatus.PendingApproval;

  var model = new ManagerRfqDetailModel
       {
          Id = rfq.Id,
                RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}",
       Title = rfq.Title,
    Description = rfq.Description,
   Department = rfq.Department,
     ProvinceName = provinceName,
            BudgetAmount = rfq.ApprovedBudget,
        Status = rfq.Status,
     StatusText = rfq.Status.ToString(),
      BuyerName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}".Trim() : "Unknown",
       BuyerEmail = buyer?.Email ?? "",
      BuyerCompany = buyer?.Company ?? "",
            SubmittedForApprovalOnUtc = rfq.SubmittedForApprovalOnUtc ?? DateTime.UtcNow,
         DaysPending = daysPending,
      PublicationDateUtc = rfq.PublicationDateUtc,
       ClosingDateUtc = rfq.ClosingDateUtc,
   CreatedOnUtc = rfq.CreatedOnUtc,
      CanApprove = canApprove,
     CanReject = canReject
      };

 return View(model);
    }
    }
}
