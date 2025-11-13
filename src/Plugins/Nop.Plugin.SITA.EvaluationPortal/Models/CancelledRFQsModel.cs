using Nop.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    public partial record CancelledRFQsModel : BaseNopModel
    {
        public CancelledRFQsModel()
        {
            RFQs = new List<CancelledRFQItemModel>();
            AvailableDepartments = new List<string>();
            AvailableCancelledByUsers = new List<string>();
            SummaryStatistics = new CancelledRFQsSummaryModel();
            Paging = new CancelledRFQsPagingModel();
            FilterCriteria = new CancelledRFQsFilterModel();
        }

        /// <summary>
        /// Current filter criteria
        /// </summary>
        public CancelledRFQsFilterModel FilterCriteria { get; set; }

        // Filter properties
        [Display(Name = "Department")]
        public string SelectedDepartment { get; set; } = "";

        [Display(Name = "RFQ Number")]
        public string RFQNumber { get; set; } = "";

        [Display(Name = "Title")]
        public string Title { get; set; } = "";

        [Display(Name = "Cancelled By")]
        public string CancelledByUser { get; set; } = "";

        [Display(Name = "Cancelled From Date")]
        public string CancelledFromDate { get; set; } = "";

        [Display(Name = "Cancelled To Date")]
        public string CancelledToDate { get; set; } = "";

        // Data properties
        public IList<CancelledRFQItemModel> RFQs { get; set; }
        public IList<string> AvailableDepartments { get; set; }
        public IList<string> AvailableCancelledByUsers { get; set; }

        // Paging
        public CancelledRFQsPagingModel Paging { get; set; }

        // Counts
        public int TotalCount { get; set; }
        public int FilteredCount { get; set; }

        // Summary statistics
        public CancelledRFQsSummaryModel SummaryStatistics { get; set; }

    }

    public partial record CancelledRFQItemModel : BaseNopModel
    {
        public int Id { get; set; }
        public string RFQNumber { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public System.DateTime? ClosingDate { get; set; }
        public System.DateTime? CancelledDate { get; set; }
        public string CancelledByUser { get; set; }
        public int TotalSubmissions { get; set; }
        public string Description { get; set; }
    }

    public partial record CancelledRFQsPagingModel : BaseNopModel
    {
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => (int)System.Math.Ceiling((double)TotalRecords / PageSize);
        public bool HasPreviousPage => PageIndex > 0;
        public bool HasNextPage => PageIndex < TotalPages - 1;
    }

    /// <summary>
    /// Summary statistics model for cancelled RFQs
    /// </summary>
    public partial record CancelledRFQsSummaryModel : BaseNopModel
    {
        /// <summary>
        /// Total number of cancelled RFQs
        /// </summary>
        public int TotalRFQs { get; set; }

        /// <summary>
        /// Number of unique departments with cancelled RFQs
        /// </summary>
        public int DepartmentCount { get; set; }

        /// <summary>
        /// Total submissions across all cancelled RFQs
        /// </summary>
        public int TotalSubmissions { get; set; }

        /// <summary>
        /// Number of RFQs cancelled this month
        /// </summary>
        public int CancelledThisMonth { get; set; }

        /// <summary>
        /// Number of RFQs cancelled in the last 30 days
        /// </summary>
        public int RecentlyCancelled { get; set; }

        /// <summary>
        /// Total value of cancelled RFQs (if available)
        /// </summary>
        public decimal TotalCancelledValue { get; set; }

        public int TotalCancelledRFQs { get; set; } // Alias for clarity in UI

        public int TotalWithSubmissions { get; set; }

    }

    /// <summary>
    /// Filter model for cancelled RFQs
    /// </summary>
    public partial record CancelledRFQsFilterModel : BaseNopModel
    {
        /// <summary>
        /// Department filter
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Search term (RFQ Number or Title)
        /// </summary>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Cancelled date from filter
        /// </summary>
        public DateTime? CancelledFromDate { get; set; }

        /// <summary>
        /// Cancelled date to filter
        /// </summary>
        public DateTime? CancelledToDate { get; set; }

        /// <summary>
        /// Cancelled by user filter
        /// </summary>
        public string CancelledByUser { get; set; }
    }
}