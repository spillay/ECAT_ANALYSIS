using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents RFQ evaluation details model
    /// </summary>
    public partial record RFQEvaluationDetailsModel : BaseNopModel
    {
        public RFQEvaluationDetailsModel()
        {
            Submissions = new List<RFQSubmissionEvaluationModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ number/reference
        /// </summary>
        public string RFQNumber { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the projected budget
        /// </summary>
        public decimal ProjectedBudget { get; set; }

        /// <summary>
        /// Gets or sets the list of submissions for this RFQ
        /// </summary>
        public IList<RFQSubmissionEvaluationModel> Submissions { get; set; }

        /// <summary>
        /// Gets the total number of submissions
        /// </summary>
        public int TotalSubmissions => Submissions.Count;

        /// <summary>
        /// Gets the number of qualified submissions
        /// </summary>
        public int QualifiedSubmissions => Submissions.Count(s => s.IsQualified);

        /// <summary>
        /// Gets the number of disqualified submissions
        /// </summary>
        public int DisqualifiedSubmissions => Submissions.Count(s => !s.IsQualified);
    }

    /// <summary>
    /// Represents RFQ submission evaluation model
    /// </summary>
    public partial record RFQSubmissionEvaluationModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the submission ID
        /// </summary>
        public int SubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the supplier ID
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the bid reference
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the total amount
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the submission date
        /// </summary>
        public DateTime SubmissionDate { get; set; }

        /// <summary>
        /// Gets or sets whether this submission is qualified
        /// </summary>
        public bool IsQualified { get; set; }

        /// <summary>
        /// Gets or sets whether CSD check passed
        /// </summary>
        public bool CSDPassed { get; set; }

        /// <summary>
        /// Gets or sets whether tender clauses check passed
        /// </summary>
        public bool ClausesPassed { get; set; }

        /// <summary>
        /// Gets or sets the evaluation status
        /// </summary>
        public string EvaluationStatus { get; set; }

        /// <summary>
        /// Gets or sets whether evaluation can be started
        /// </summary>
        public bool CanStartEvaluation { get; set; }

        /// <summary>
        /// Gets or sets whether disqualification reasons should be shown
        /// </summary>
        public bool ShowViewReasons { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier accepted all special conditions
        /// </summary>
        public bool AcceptAllSpecialConditions { get; set; }

        /// <summary>
        /// Gets or sets the non-accepted conditions
        /// </summary>
        public string NonAcceptedConditions { get; set; }

        /// <summary>
        /// Gets or sets the alternative solution
        /// </summary>
        public string AlternativeSolution { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire data for evaluation (grouped by questionnaire type)
        /// </summary>
        public IDictionary<string, QuestionnaireDataModel> QuestionnaireData { get; set; } = new Dictionary<string, QuestionnaireDataModel>();
    }

    /// <summary>
    /// Represents questionnaire data for a specific questionnaire type
    /// </summary>
    public partial record QuestionnaireDataModel
    {
        /// <summary>
        /// Gets or sets the questionnaire type
        /// </summary>
        public string QuestionnaireType { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire name
        /// </summary>
        public string QuestionnaireName { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire questions
        /// </summary>
        public IList<DisclosureQuestionModel> Questions { get; set; } = new List<DisclosureQuestionModel>();

        /// <summary>
        /// Gets or sets the questionnaire responses
        /// </summary>
        public IList<DisclosureResponseModel> Responses { get; set; } = new List<DisclosureResponseModel>();
    }

    /// <summary>
    /// Represents a disclosure questionnaire question
    /// </summary>
    public partial record DisclosureQuestionModel
    {
        /// <summary>
        /// Gets or sets the question ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the question key
        /// </summary>
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the question type
        /// </summary>
        public string QuestionType { get; set; }

        /// <summary>
        /// Gets or sets the question category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets whether the question is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Represents a disclosure questionnaire response
    /// </summary>
    public partial record DisclosureResponseModel
    {
        /// <summary>
        /// Gets or sets the response ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the question ID
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the response value
        /// </summary>
        public string ResponseValue { get; set; }

        /// <summary>
        /// Gets or sets the response text
        /// </summary>
        public string ResponseText { get; set; }

        /// <summary>
        /// Gets or sets the numeric value
        /// </summary>
        public decimal? NumericValue { get; set; }

        /// <summary>
        /// Gets or sets the date value
        /// </summary>
        public DateTime? DateValue { get; set; }
    }
}
