using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Represents the RFQ service interface
    /// </summary>
    public interface ISupplierRFQService
    {
        /// <summary>
        /// Gets all published RFQs
        /// </summary>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="searchTitle">Search by title</param>
        /// <param name="searchDepartment">Search by department</param>
        /// <param name="searchCategory">Search by category</param>
        /// <param name="searchStatus">Search by status</param>
        /// <param name="publicationDateFrom">Publication date from</param>
        /// <param name="publicationDateTo">Publication date to</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of RFQs
        /// </returns>
        Task<IPagedList<RFQModel>> GetPublishedRFQsAsync(
            int pageIndex = 0,
            int pageSize = int.MaxValue,
            string searchTitle = null,
            string searchDepartment = null,
            string searchCategory = null,
            RFQStatus? searchStatus = null,
            DateTime? publicationDateFrom = null,
            DateTime? publicationDateTo = null,
            int supplierId = 0);

        /// <summary>
        /// Gets newly published RFQs (within last 30 days)
        /// </summary>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of newly published RFQs
        /// </returns>
        Task<IPagedList<RFQModel>> GetNewlyPublishedRFQsAsync(int pageIndex = 0, int pageSize = 20, int supplierId = 0);

        /// <summary>
        /// Gets an RFQ by identifier
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the RFQ model
        /// </returns>
        Task<RFQModel> GetRFQByIdAsync(int rfqId, int? supplierId);

        /// <summary>
        /// Gets RFQs by status
        /// </summary>
        /// <param name="status">RFQ status</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of RFQs
        /// </returns>
        Task<IPagedList<RFQModel>> GetRFQsByStatusAsync(RFQStatus status, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets RFQ submissions by supplier
        /// </summary>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of RFQ submissions
        /// </returns>
        Task<IPagedList<RFQSubmissionModel>> GetRFQSubmissionsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets pending RFQ submissions by supplier
        /// </summary>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of pending RFQ submissions
        /// </returns>
        Task<IPagedList<RFQSubmissionModel>> GetPendingRFQSubmissionsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets submitted RFQ bids by supplier
        /// </summary>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of submitted RFQ bids
        /// </returns>
        Task<IPagedList<RFQSubmissionModel>> GetSubmittedRFQBidsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets submitted bids with RFQ data for display
        /// </summary>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of RFQ models with submitted bid data
        /// </returns>
        Task<IPagedList<RFQModel>> GetSubmittedBidsWithRFQDataAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Submits an RFQ bid
        /// </summary>
        /// <param name="submission">RFQ submission model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the submission result
        /// </returns>
        Task<bool> SubmitRFQBidAsync(RFQSubmissionModel submission);

        /// <summary>
        /// Updates an RFQ submission
        /// </summary>
        /// <param name="submission">RFQ submission model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the update result
        /// </returns>
        Task<bool> UpdateRFQSubmissionAsync(RFQSubmissionModel submission);

        /// <summary>
        /// Withdraws an RFQ submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the withdrawal result
        /// </returns>
        Task<bool> WithdrawRFQSubmissionAsync(int submissionId, int supplierId);

        /// <summary>
        /// Checks if supplier has already submitted a bid for an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if supplier has submitted a bid; otherwise false
        /// </returns>
        Task<bool> HasSupplierSubmittedBidAsync(int rfqId, int supplierId);

        /// <summary>
        /// Gets RFQ submission by RFQ and supplier
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the RFQ submission model if found; otherwise null
        /// </returns>
        Task<RFQSubmissionModel> GetRFQSubmissionAsync(int rfqId, int supplierId);

        /// <summary>
        /// Gets RFQ categories
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of RFQ categories
        /// </returns>
        Task<IList<string>> GetRFQCategoriesAsync();

        /// <summary>
        /// Gets departments
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        Task<IList<string>> GetDepartmentsAsync();

        /// <summary>
        /// Acknowledges an RFQ for a supplier
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the acknowledgement result
        /// </returns>
        Task<bool> AcknowledgeRFQAsync(int rfqId, int supplierId);

        /// <summary>
        /// Checks if supplier has acknowledged an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if supplier has acknowledged the RFQ; otherwise false
        /// </returns>
        Task<bool> HasSupplierAcknowledgedRFQAsync(int rfqId, int supplierId);

        /// <summary>
        /// Gets acknowledged RFQs for a supplier (pending submissions)
        /// </summary>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of acknowledged RFQs
        /// </returns>
        Task<IPagedList<RFQModel>> GetAcknowledgedRFQsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue);

        #region Phase 2: Enhanced Bid Submission Methods

        /// <summary>
        /// Gets or creates a draft submission ID for initialization (doesn't overwrite existing data)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the submission identifier
        /// </returns>
        Task<int> GetOrCreateDraftSubmissionIdAsync(int rfqId, int supplierId);

        /// <summary>
        /// Creates or updates a draft submission
        /// </summary>
        /// <param name="model">Bid submission wizard model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the submission identifier
        /// </returns>
        Task<int> CreateOrUpdateDraftAsync(BidSubmissionWizardModel model);

        /// <summary>
        /// Loads questionnaire data for bid submission wizard
        /// </summary>
        /// <param name="model">Bid submission wizard model</param>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task LoadQuestionnaireDataAsync(BidSubmissionWizardModel model, int submissionId);

        /// <summary>
        /// Loads clauses questionnaire data for bid submission wizard
        /// </summary>
        /// <param name="model">Bid submission wizard model</param>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task LoadClausesQuestionnaireDataAsync(BidSubmissionWizardModel model, int submissionId);

        /// <summary>
        /// Loads saved pricing data for bid submission wizard
        /// </summary>
        /// <param name="model">Bid submission wizard model</param>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task LoadSavedPricingAsync(BidSubmissionWizardModel model, int submissionId);

        /// <summary>
        /// Gets a draft submission for editing
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the draft submission or null if not found
        /// </returns>
        Task<RFQSubmissionModel> GetDraftSubmissionAsync(int rfqId, int supplierId);

        /// <summary>
        /// Saves a bid document using NopCommerce Download entity
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="fileContent">File content as byte array</param>
        /// <param name="fileName">Original file name</param>
        /// <param name="contentType">File content type</param>
        /// <param name="documentType">Document type category</param>
        /// <param name="description">Document description</param>
        /// <param name="isRequired">Whether the document is required</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the document identifier
        /// </returns>
        Task<int> SaveBidDocumentAsync(int submissionId, byte[] fileContent, string fileName,
            string contentType, string documentType, string description, bool isRequired = false);

        /// <summary>
        /// Gets submission documents
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of submission documents
        /// </returns>
        Task<IList<RFQSubmissionDocumentModel>> GetSubmissionDocumentsAsync(int submissionId);

        /// <summary>
        /// Deletes a submission document
        /// </summary>
        /// <param name="documentId">Document identifier</param>
        /// <param name="submissionId">Submission identifier for security validation</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if deleted successfully
        /// </returns>
        Task<bool> DeleteSubmissionDocumentAsync(int documentId, int submissionId);

        /// <summary>
        /// Saves disclosure responses
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="responses">List of disclosure responses</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if saved successfully
        /// </returns>
        Task<bool> SaveDisclosureResponsesAsync(int submissionId, IList<DisclosureResponseModel> responses);

        /// <summary>
        /// Gets disclosure responses for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of disclosure responses
        /// </returns>
        Task<IList<DisclosureResponseModel>> GetDisclosureResponsesAsync(int submissionId);

        /// <summary>
        /// Submits a final bid (converts draft to submitted)
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if submitted successfully
        /// </returns>
        Task<bool> SubmitBidFinalAsync(int submissionId);

        /// <summary>
        /// Validates a submission before final submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the validation result
        /// </returns>
        Task<ValidationResult> ValidateSubmissionAsync(int submissionId);

        /// <summary>
        /// Generates a unique bid reference number
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the generated bid reference
        /// </returns>
        Task<string> GenerateBidReferenceAsync();

        /// <summary>
        /// Gets submission items for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of submission items
        /// </returns>
        Task<IList<RFQSubmissionItemModel>> GetSubmissionItemsAsync(int submissionId);

        /// <summary>
        /// Saves submission items
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="items">List of submission items</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if saved successfully
        /// </returns>
        Task<bool> SaveSubmissionItemsAsync(int submissionId, IList<RFQSubmissionItemModel> items);

        #endregion

        #region Submission Status Management

        /// <summary>
        /// Updates submission status with validation
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="status">New status</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if status was updated successfully
        /// </returns>
        Task<bool> UpdateSubmissionStatusAsync(int submissionId, string status);

        /// <summary>
        /// Completes a wizard step and updates status accordingly
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="step">Wizard step to complete (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step was completed successfully
        /// </returns>
        Task<bool> CompleteWizardStepAsync(int submissionId, int step);

        /// <summary>
        /// Validates if step transition is allowed
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="targetStep">Target wizard step (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if transition is allowed
        /// </returns>
        Task<bool> CanProgressToStepAsync(int submissionId, int targetStep);

        /// <summary>
        /// Gets the current wizard step for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the current wizard step (1-4)
        /// </returns>
        Task<int> GetCurrentWizardStepAsync(int submissionId);

        /// <summary>
        /// Gets completion percentage for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the completion percentage (0-100)
        /// </returns>
        Task<int> GetSubmissionCompletionPercentageAsync(int submissionId);

        /// <summary>
        /// Saves preferential goal claims for an RFQ submission
        /// </summary>
        /// <param name="submissionId">RFQ submission identifier</param>
        /// <param name="goalClaims">List of goal claims with claimed points</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the save result
        /// </returns>
        Task<bool> SavePreferentialGoalClaimsAsync(int submissionId, IList<PreferentialGoalClaimModel> goalClaims);

        /// <summary>
        /// Gets preferential goal claims for an RFQ submission
        /// </summary>
        /// <param name="submissionId">RFQ submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of goal claims
        /// </returns>
        Task<IList<PreferentialGoalClaimModel>> GetPreferentialGoalClaimsAsync(int submissionId);

        /// <summary>
        /// Saves evidence file for a preferential goal claim
        /// </summary>
        /// <param name="submissionId">RFQ submission identifier</param>
        /// <param name="goalId">Preferential goal identifier</param>
        /// <param name="file">Evidence file to upload</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the download ID of the uploaded file
        /// </returns>
        Task<int> SavePreferentialGoalEvidenceAsync(int submissionId, int goalId, IFormFile file);

        /// <summary>
        /// Gets preferential goals metadata for an RFQ with caching (Phase 2 Enhancement)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of preferential goals with metadata
        /// </returns>
        Task<IList<PreferentialGoalResponseModel>> GetPreferentialGoalsWithMetadataAsync(int rfqId);

        /// <summary>
        /// Gets enriched preferential goal claims with all metadata (Phase 2 Enhancement)
        /// </summary>
        /// <param name="submissionId">RFQ submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the enriched preferential goal claims
        /// </returns>
        Task<IList<PreferentialGoalResponseModel>> GetEnrichedPreferentialGoalClaimsAsync(int submissionId);

        #endregion
    }
}
