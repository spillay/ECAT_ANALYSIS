using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.SupplierPortal.Models
{
    /// <summary>
    /// Represents an RFQ (Request for Quotation) model
    /// </summary>
    public partial record RFQModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ description
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the RFQ reference number
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.ReferenceNumber")]
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the department name
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Department")]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.PublicationDate")]
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.ClosingDate")]
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the estimated value
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.EstimatedValue")]
        public decimal? EstimatedValue { get; set; }

        /// <summary>
        /// Gets or sets the RFQ status
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Status")]
        public RFQStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the RFQ category
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Category")]
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets whether the RFQ is urgent
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.IsUrgent")]
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Gets or sets the contact person
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.ContactPerson")]
        public string ContactPerson { get; set; }

        /// <summary>
        /// Gets or sets the contact email
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.ContactEmail")]
        public string ContactEmail { get; set; }

        /// <summary>
        /// Gets or sets the document attachments
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Fields.Documents")]
        public string Documents { get; set; }

        /// <summary>
        /// Gets or sets whether the current supplier has acknowledged this RFQ
        /// </summary>
        public bool IsAcknowledged { get; set; }

        /// <summary>
        /// Gets or sets the acknowledgement date for the current supplier
        /// </summary>
        public DateTime? AcknowledgedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets whether the current supplier has submitted a bid
        /// </summary>
        public bool HasSubmittedBid { get; set; }

        /// <summary>
        /// Gets or sets the submission date for the current supplier's bid
        /// </summary>
        public DateTime? SubmissionDate { get; set; }

        /// <summary>
        /// Gets or sets the bid reference number for the current supplier's bid
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the created date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the updated date
        /// </summary>
        public DateTime UpdatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the order items/products requested in this RFQ
        /// </summary>
        public IList<RFQOrderItemModel> OrderItems { get; set; } = new List<RFQOrderItemModel>();

        /// <summary>
        /// Gets or sets the special conditions for this RFQ
        /// </summary>
        public string SpecialConditions { get; set; }
    }

    /// <summary>
    /// Represents an RFQ list model
    /// </summary>
    public partial record RFQListModel : BasePagedListModel<RFQModel>
    {
        /// <summary>
        /// Gets or sets the search model
        /// </summary>
        public RFQSearchModel SearchModel { get; set; }
    }

    /// <summary>
    /// Represents an RFQ search model
    /// </summary>
    public partial record RFQSearchModel : BaseSearchModel
    {
        /// <summary>
        /// Gets or sets the search title
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.Title")]
        public string SearchTitle { get; set; }

        /// <summary>
        /// Gets or sets the search department
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.Department")]
        public string SearchDepartment { get; set; }

        /// <summary>
        /// Gets or sets the search status
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.Status")]
        public RFQStatus? SearchStatus { get; set; }

        /// <summary>
        /// Gets or sets the search category
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.Category")]
        public string SearchCategory { get; set; }

        /// <summary>
        /// Gets or sets the publication date from
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.PublicationDateFrom")]
        public DateTime? PublicationDateFrom { get; set; }

        /// <summary>
        /// Gets or sets the publication date to
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQ.Search.PublicationDateTo")]
        public DateTime? PublicationDateTo { get; set; }
    }

    /// <summary>
    /// Represents RFQ submission model
    /// </summary>
    public partial record RFQSubmissionModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ model
        /// </summary>
        public RFQModel RFQ { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title for display purposes
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Gets or sets the supplier identifier
        /// </summary>
        public int SupplierId { get; set; }

		/// <summary>
		/// Gets or sets the quoted price
		/// </summary>
		[NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.QuotedPrice")]
        [Required]
        public decimal QuotedPrice { get; set; }

        /// <summary>
        /// Gets or sets the delivery timeframe
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.DeliveryTimeframe")]
        public string DeliveryTimeframe { get; set; }

        /// <summary>
        /// Gets or sets the proposal notes
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.ProposalNotes")]
        public string ProposalNotes { get; set; }

        /// <summary>
        /// Gets or sets the proposed solution
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.ProposedSolution")]
        public string ProposedSolution { get; set; }

        /// <summary>
        /// Gets or sets the terms and conditions
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.Terms")]
        public string Terms { get; set; }

        /// <summary>
        /// Gets or sets the submission date
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.SubmissionDate")]
        public DateTime SubmissionDate { get; set; }

        /// <summary>
        /// Gets or sets the submission status
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.Status")]
        public SubmissionStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the supporting documents
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.RFQSubmission.Fields.SupportingDocuments")]
        public string SupportingDocuments { get; set; }

        #region Phase 2: Enhanced Fields

        /// <summary>
        /// Gets or sets the bid reference number
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the total amount
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the submission status as string
        /// </summary>
        public string SubmissionStatus { get; set; }

        /// <summary>
        /// Gets or sets whether this is a draft submission
        /// </summary>
        public bool IsDraft { get; set; }

        /// <summary>
        /// Gets or sets the creation date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the submitted date
        /// </summary>
        public DateTime? SubmittedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the last modified date
        /// </summary>
        public DateTime LastModifiedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets whether all special conditions are accepted
        /// </summary>
        public bool AcceptAllSpecialConditions { get; set; }

        /// <summary>
        /// Gets or sets the special conditions that are not accepted
        /// </summary>
        public string NonAcceptedConditions { get; set; }

        /// <summary>
        /// Gets or sets the alternative solution proposed by the supplier
        /// </summary>
        public string AlternativeSolution { get; set; }

        #endregion
    }
    /// <summary>
    /// Represents a required Supporting Document for submission
    /// </summary>
    public partial record SupportingDocumentModel : BaseNopEntityModel
    {
        public string Name { get; set; }
        public bool IsUploaded { get; set; } = false;
        public string UploadedFileName { get; set; }
        public int? DownloadId { get; set; }

        public string Base64Content { get; set; }
        public string MimeType { get; set; }     
    }

    /// <summary>
    /// Represents wizard-based bid submission model
    /// </summary>
    public partial record BidSubmissionWizardModel : BaseNopEntityModel
    {
		public string ForexDesc { get; set; }
		public BidSubmissionWizardModel()
        {
            // Step 2: Pricing Schedule
            OrderItems = new List<BidOrderItemModel>();


			



		// Step 3: Supporting Documents
		SupportingDocuments = new List<SupportingDocumentModel>
        {
            new SupportingDocumentModel { Name = "BEE Certificate" },
            new SupportingDocumentModel { Name = "Tax Compliance Certificate" },
            new SupportingDocumentModel { Name = "Technical Proposal" },
            new SupportingDocumentModel { Name = "Company Profile" },
        };

            // Step 1: Disclosure (Dynamic Questionnaire)
            DisclosureQuestions = new List<RFQQuestion>();
            DisclosureResponses = new Dictionary<string, string>();

            // Step 4: Clauses Questions
            ClausesQuestions = new List<RFQQuestion>();
            ClausesResponses = new Dictionary<string, string>();

            // Step 3: SBD Forms (all required)
            SbdForms = new List<SbdFormModel>
        {
            new SbdFormModel { Name = "SBD 1" },
            new SbdFormModel { Name = "SBD 4" },
            new SbdFormModel { Name = "SBD 6.1" }
        };

			var SelectedCurrency = "ZAR";
			var AvailableCurrencies = new List<SelectListItem>
		{
			new SelectListItem { Text = "ZAR", Value = "ZAR" },
			new SelectListItem { Text = "USD", Value = "USD" },
			new SelectListItem { Text = "EUR", Value = "EUR" }
		};
		}

        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RFQId { get; set; }
        public int ProvinceId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ model
        /// </summary>
        public RFQModel RFQ { get; set; }

        /// <summary>
        /// Gets or sets the current step (1-4)
        /// </summary>
        public int CurrentStep { get; set; } = 1;

        /// <summary>
        /// Gets or sets the supplier identifier
        /// </summary>
        public int SupplierId { get; set; }

        // Step 1: Disclosure Questions
        public IList<RFQQuestion> DisclosureQuestions { get; set; }
        public IDictionary<string, string> DisclosureResponses { get; set; }

        // Step 2: Pricing Schedule
        public IList<BidOrderItemModel> OrderItems { get; set; }
        public decimal TotalQuotedPrice { get; set; }
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.BidSubmission.Fields.DeliveryTimeframe")]
        public string DeliveryTimeframe { get; set; }

        // Step 3: Supporting Documents
        public IList<SupportingDocumentModel> SupportingDocuments { get; set; }
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.BidSubmission.Fields.ProposalNotes")]
        public string ProposalNotes { get; set; }

        // Step 3: SBD Forms
        public IList<SbdFormModel> SbdForms { get; set; }

        // Step 4: Clauses Questions
        public int? ClausesQuestionnaireId { get; set; }
        public IList<RFQQuestion> ClausesQuestions { get; set; }
        public IDictionary<string, string> ClausesResponses { get; set; }

        // Step 4: Terms & Conditions
        public bool AcceptTermsAndConditions { get; set; }

        // Step 4: Final submission
        public DateTime? SubmissionDate { get; set; }
        public bool IsCompleted { get; set; }

        // Special conditions
        public bool AcceptAllSpecialConditions { get; set; }
        public string NonAcceptedConditions { get; set; }
        public string AlternativeSolution { get; set; }

        // Optional: Questionnaire references
        public int? QuestionnaireId { get; set; }
    }

    /// <summary>
    /// Represents a required SBD form for submission
    /// </summary>
    public partial record SbdFormModel : BaseNopEntityModel
    {
        public string Name { get; set; }
        public bool IsRequired { get; set; } = true;
        public bool IsUploaded { get; set; } = false;
        public string UploadedFileName { get; set; }
        public int? DownloadId { get; set; }
    }

    /// <summary>
    /// Represents bid order item model for pricing schedule
    /// </summary>
    public partial record BidOrderItemModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the order item identifier
        /// </summary>
        public int OrderItemId { get; set; }

        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the product SKU
        /// </summary>
        public string ProductSku { get; set; }

        /// <summary>
        /// Gets or sets the requested quantity
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit price quoted by supplier
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.SupplierPortal.BidOrderItem.Fields.UnitPrice")]
        public decimal? UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the total price for this item
        /// </summary>
        public decimal? TotalPrice => UnitPrice.HasValue ? UnitPrice * Quantity : null;

        /// <summary>
        /// Gets or sets the product specifications
        /// </summary>
        public string Specifications { get; set; }

        /// <summary>
        /// Gets or sets the special conditions for this item
        /// </summary>
        public string SpecialConditions { get; set; }

        /// <summary>
        /// Gets or sets additional notes for this item
        /// </summary>
        public string Notes { get; set; }

		///<summary>
		/// This will ensure the VAT Inclusive Indicator is stored
		/// 20251110: Added by the SITA Dev Team for Mock Exercise
		/// </summary>
		public bool VatInd { get; set; }

        public string ForexDesc { get; set; }
	}

    /// <summary>
    /// Represents RFQ status enumeration
    /// </summary>
    public enum RFQStatus
    {
        /// <summary>
        /// Draft
        /// </summary>
        Draft = 10,

        /// <summary>
        /// New - Recently published and not yet acknowledged
        /// </summary>
        New = 15,

        /// <summary>
        /// Published
        /// </summary>
        Published = 20,

        /// <summary>
        /// Acknowledged - Viewed by supplier but no submission yet
        /// </summary>
        Acknowledged = 25,

        /// <summary>
        /// Closed
        /// </summary>
        Closed = 30,

        /// <summary>
        /// Cancelled
        /// </summary>
        Cancelled = 40,

        /// <summary>
        /// Awarded
        /// </summary>
        Awarded = 50
    }

    /// <summary>
    /// Represents submission status enumeration
    /// </summary>
    public enum SubmissionStatus
    {
        /// <summary>
        /// Draft
        /// </summary>
        Draft = 10,

        /// <summary>
        /// Submitted
        /// </summary>
        Submitted = 20,

        /// <summary>
        /// Under Review
        /// </summary>
        UnderReview = 30,

        /// <summary>
        /// Accepted
        /// </summary>
        Accepted = 40,

        /// <summary>
        /// Rejected
        /// </summary>
        Rejected = 50,

        /// <summary>
        /// Withdrawn
        /// </summary>
        Withdrawn = 60
    }

    /// <summary>
    /// Represents an RFQ order item model
    /// </summary>
    public partial record RFQOrderItemModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the product SKU
        /// </summary>
        public string ProductSku { get; set; }

        /// <summary>
        /// Gets or sets the quantity
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit of measure
        /// </summary>
        public string UnitOfMeasure { get; set; }

        /// <summary>
        /// Gets or sets the product specifications/description
        /// </summary>
        public string ProductSpecifications { get; set; }

        /// <summary>
        /// Gets or sets the unit price
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the total price (quantity * unit price)
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the product category
        /// </summary>
        public string ProductCategory { get; set; }
    }

    #region Phase 2: Enhanced Bid Submission Models

    /// <summary>
    /// Represents a validation result for submission validation
    /// </summary>
    public partial record ValidationResult
    {
        public ValidationResult()
        {
            Errors = new List<string>();
        }

        /// <summary>
        /// Gets or sets whether the validation passed
        /// </summary>
        public bool IsValid => !Errors.Any();

        /// <summary>
        /// Gets or sets the list of validation errors
        /// </summary>
        public IList<string> Errors { get; set; }

        /// <summary>
        /// Adds a validation error
        /// </summary>
        /// <param name="error">Error message</param>
        public void AddError(string error)
        {
            Errors.Add(error);
        }
    }

    /// <summary>
    /// Represents an RFQ submission document model
    /// </summary>
    public partial record RFQSubmissionDocumentModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the download identifier
        /// </summary>
        public int DownloadId { get; set; }

        /// <summary>
        /// Gets or sets the document type
        /// </summary>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the document category
        /// </summary>
        public string DocumentCategory { get; set; }

        /// <summary>
        /// Gets or sets whether this document is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the document description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the upload date
        /// </summary>
        public DateTime UploadedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the original file name
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the file size in bytes
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Gets or sets the download URL
        /// </summary>
        public string DownloadUrl { get; set; }
    }

    /// <summary>
    /// Represents a disclosure response model
    /// </summary>
    public partial record DisclosureResponseModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the question key
        /// </summary>
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the response value
        /// </summary>
        public string ResponseValue { get; set; }

        /// <summary>
        /// Gets or sets the response type
        /// </summary>
        public string ResponseType { get; set; }

        /// <summary>
        /// Gets or sets whether this question is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Represents an RFQ submission item model
    /// </summary>
    public partial record RFQSubmissionItemModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the order item identifier
        /// </summary>
        public int OrderItemId { get; set; }

        /// <summary>
        /// Gets or sets the unit price
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the quantity
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the line total
        /// </summary>
        public decimal LineTotal { get; set; }

        /// <summary>
        /// Gets or sets the product SKU
        /// </summary>
        public string ProductSku { get; set; }

        /// <summary>
        /// Gets or sets the product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the supplier part number
        /// </summary>
        public string SupplierPartNumber { get; set; }

        /// <summary>
        /// Gets or sets the specifications
        /// </summary>
        public string Specifications { get; set; }

        /// <summary>
        /// Gets or sets the lead time in days
        /// </summary>
        public int LeadTimeDays { get; set; }

        /// <summary>
        /// Gets or sets the notes
        /// </summary>
        public string Notes { get; set; }

		///<summary>
		/// This will ensure the VAT Inclusive Indicator is stored
		/// 20251110: Added by the SITA Dev Team for Mock Exercise
		/// </summary>
		public bool VatInd { get; set; }


	}

    /// <summary>
    /// Represents a disclosure question model for dynamic forms
    /// </summary>
    public partial record DisclosureQuestionModel : BaseNopEntityModel
    {
        public DisclosureQuestionModel()
        {
            Options = new List<DisclosureQuestionOptionModel>();
        }

        /// <summary>
        /// Gets or sets the question key/identifier
        /// </summary>
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the response type (Boolean, Text, MultiChoice, Number, Date)
        /// </summary>
        public string ResponseType { get; set; }

        /// <summary>
        /// Gets or sets whether this question is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the help text for the question
        /// </summary>
        public string HelpText { get; set; }

        /// <summary>
        /// Gets or sets the validation pattern for text responses
        /// </summary>
        public string ValidationPattern { get; set; }

        /// <summary>
        /// Gets or sets the default value
        /// </summary>
        public string DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the question category/group
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the list of options for multi-choice questions
        /// </summary>
        public IList<DisclosureQuestionOptionModel> Options { get; set; }
    }

    /// <summary>
    /// Represents a disclosure question option for multi-choice questions
    /// </summary>
    public partial record DisclosureQuestionOptionModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the option key/value
        /// </summary>
        public string OptionKey { get; set; }

        /// <summary>
        /// Gets or sets the option display text
        /// </summary>
        public string OptionText { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets whether this option is selected by default
        /// </summary>
        public bool IsDefault { get; set; }
    }

    /// <summary>
    /// Represents a disclosure form configuration model
    /// </summary>
    public partial record DisclosureFormConfigModel : BaseNopEntityModel
    {
        public DisclosureFormConfigModel()
        {
            Questions = new List<DisclosureQuestionModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the form title
        /// </summary>
        public string FormTitle { get; set; }

        /// <summary>
        /// Gets or sets the form description/instructions
        /// </summary>
        public string FormDescription { get; set; }

        /// <summary>
        /// Gets or sets whether this form is enabled
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the list of questions in this form
        /// </summary>
        public IList<DisclosureQuestionModel> Questions { get; set; }
    }

    /// <summary>
    /// Represents a disclosure form display model for rendering
    /// </summary>
    public partial record DisclosureFormDisplayModel : BaseNopEntityModel
    {
        public DisclosureFormDisplayModel()
        {
            FormSections = new List<DisclosureFormSectionModel>();
        }

        /// <summary>
        /// Gets or sets the form title
        /// </summary>
        public string FormTitle { get; set; }

        /// <summary>
        /// Gets or sets the form description
        /// </summary>
        public string FormDescription { get; set; }

        /// <summary>
        /// Gets or sets the submission identifier
        /// </summary>
        public int SubmissionId { get; set; }

        /// <summary>
        /// Gets or sets whether the form is read-only
        /// </summary>
        public bool IsReadOnly { get; set; }

        /// <summary>
        /// Gets or sets the form sections grouped by category
        /// </summary>
        public IList<DisclosureFormSectionModel> FormSections { get; set; }
    }

    /// <summary>
    /// Represents a section within a disclosure form
    /// </summary>
    public partial record DisclosureFormSectionModel : BaseNopEntityModel
    {
        public DisclosureFormSectionModel()
        {
            Questions = new List<DisclosureFormQuestionModel>();
        }

        /// <summary>
        /// Gets or sets the section title
        /// </summary>
        public string SectionTitle { get; set; }

        /// <summary>
        /// Gets or sets the section description
        /// </summary>
        public string SectionDescription { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the questions in this section
        /// </summary>
        public IList<DisclosureFormQuestionModel> Questions { get; set; }
    }

    /// <summary>
    /// Represents a question with its response for form display
    /// </summary>
    public partial record DisclosureFormQuestionModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the question model
        /// </summary>
        public DisclosureQuestionModel Question { get; set; }

        /// <summary>
        /// Gets or sets the response model
        /// </summary>
        public DisclosureResponseModel Response { get; set; }

        /// <summary>
        /// Gets or sets whether this question has validation errors
        /// </summary>
        public bool HasError { get; set; }

        /// <summary>
        /// Gets or sets the validation error message
        /// </summary>
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Represents a preferential goal claim model
    /// </summary>
    public partial record PreferentialGoalClaimModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the preferential goal identifier
        /// </summary>
        public int PreferentialGoalId { get; set; }

        /// <summary>
        /// Gets or sets the claimed points for this goal
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Claimed points must be greater than or equal to 0")]
        public int ClaimedPoints { get; set; }

        /// <summary>
        /// Gets or sets the evidence file download identifier (nullable)
        /// </summary>
        public int? DownloadId { get; set; }

        /// <summary>
        /// Gets or sets the evidence filename (for display purposes)
        /// </summary>
        public string EvidenceFileName { get; set; }

        /// <summary>
        /// Gets or sets the goal display name (for display purposes)
        /// </summary>
        public string GoalDisplayName { get; set; }

        /// <summary>
        /// Gets or sets the maximum points available for this goal
        /// </summary>
        public decimal MaxPoints { get; set; }
    }

    /// <summary>
    /// Represents an enriched preferential goal response model with metadata
    /// </summary>
    public partial record PreferentialGoalResponseModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RfqSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the preferential goal identifier
        /// </summary>
        public int PreferentialGoalId { get; set; }

        /// <summary>
        /// Gets or sets the claimed points for this goal
        /// </summary>
        public int ClaimedPoints { get; set; }

        /// <summary>
        /// Gets or sets the evidence file download identifier (nullable)
        /// </summary>
        public int? DownloadId { get; set; }

        /// <summary>
        /// Gets or sets the evidence filename (for display purposes)
        /// </summary>
        public string EvidenceFileName { get; set; }

        // Enhanced metadata from SITA.Core preferential goals

        /// <summary>
        /// Gets or sets the preferential goal name/description
        /// </summary>
        public string PreferentialGoal { get; set; }

        /// <summary>
        /// Gets or sets the preferential goal percentage
        /// </summary>
        public string Percentage { get; set; }

        /// <summary>
        /// Gets or sets the maximum points available for this goal
        /// </summary>
        public int MaxPoints { get; set; }

        /// <summary>
        /// Gets or sets the calculated percentage of points claimed
        /// </summary>
        public decimal ClaimedPercentage { get; set; }

        /// <summary>
        /// Gets or sets whether evidence is required for this goal
        /// </summary>
        public bool RequiresEvidence { get; set; }

        /// <summary>
        /// Gets or sets whether the evidence has been provided
        /// </summary>
        public bool HasEvidence => DownloadId.HasValue;

        /// <summary>
        /// Gets or sets the validation status of this response
        /// </summary>
        public string ValidationStatus { get; set; }
    }

    #endregion
}
