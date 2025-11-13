namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents questionnaire type constants
    /// </summary>
    public static class QuestionnaireTypes
    {
        /// <summary>
        /// RFQ Disclosure questionnaire type
        /// </summary>
        public const string RFQDisclosure = "RFQDisclosure";

        /// <summary>
        /// RFQ Clauses questionnaire type
        /// </summary>
        public const string RFQClauses = "RFQClauses";

        /// <summary>
        /// RFQ Publication questionnaire type
        /// </summary>
        public const string RFQPublication = "RFQPublication";

        /// <summary>
        /// Vendor Assessment questionnaire type
        /// </summary>
        public const string VendorAssessment = "VendorAssessment";

        /// <summary>
        /// Supplier Registration questionnaire type
        /// </summary>
        public const string SupplierRegistration = "SupplierRegistration";

        /// <summary>
        /// Compliance Assessment questionnaire type
        /// </summary>
        public const string ComplianceAssessment = "ComplianceAssessment";

        /// <summary>
        /// Financial Assessment questionnaire type
        /// </summary>
        public const string FinancialAssessment = "FinancialAssessment";

        /// <summary>
        /// Technical Assessment questionnaire type
        /// </summary>
        public const string TechnicalAssessment = "TechnicalAssessment";
    }

    /// <summary>
    /// Represents question type constants
    /// </summary>
    public static class QuestionTypes
    {
        /// <summary>
        /// Text input question type
        /// </summary>
        public const string Text = "Text";

        /// <summary>
        /// Multi-line text area question type
        /// </summary>
        public const string TextArea = "TextArea";

        /// <summary>
        /// Yes/No question type
        /// </summary>
        public const string YesNo = "YesNo";

        /// <summary>
        /// Multiple choice question type
        /// </summary>
        public const string MultiChoice = "MultiChoice";

        /// <summary>
        /// Numeric input question type
        /// </summary>
        public const string Numeric = "Numeric";

        /// <summary>
        /// Date input question type
        /// </summary>
        public const string Date = "Date";

        /// <summary>
        /// File upload question type
        /// </summary>
        public const string File = "File";

        /// <summary>
        /// Email input question type
        /// </summary>
        public const string Email = "Email";

        /// <summary>
        /// Phone number input question type
        /// </summary>
        public const string Phone = "Phone";

        /// <summary>
        /// URL input question type
        /// </summary>
        public const string Url = "Url";
    }

    /// <summary>
    /// Represents context type constants for questionnaire responses
    /// </summary>
    public static class QuestionnaireContextTypes
    {
        /// <summary>
        /// RFQ Submission context
        /// </summary>
        public const string RFQSubmission = "RFQSubmission";

        /// <summary>
        /// RFQ Publication context
        /// </summary>
        public const string RFQPublication = "RFQPublication";

        /// <summary>
        /// Vendor Assessment context
        /// </summary>
        public const string VendorAssessment = "VendorAssessment";

        /// <summary>
        /// Supplier Registration context
        /// </summary>
        public const string SupplierRegistration = "SupplierRegistration";

        /// <summary>
        /// Customer context (general)
        /// </summary>
        public const string Customer = "Customer";
    }

    /// <summary>
    /// Represents common question categories
    /// </summary>
    public static class QuestionCategories
    {
        /// <summary>
        /// Compliance related questions
        /// </summary>
        public const string Compliance = "Compliance";

        /// <summary>
        /// Financial information questions
        /// </summary>
        public const string Financial = "Financial";

        /// <summary>
        /// Technical capability questions
        /// </summary>
        public const string Technical = "Technical";

        /// <summary>
        /// Company qualifications questions
        /// </summary>
        public const string Qualifications = "Qualifications";

        /// <summary>
        /// General information questions
        /// </summary>
        public const string General = "General";

        /// <summary>
        /// Contact information questions
        /// </summary>
        public const string Contact = "Contact";

        /// <summary>
        /// Legal/Regulatory questions
        /// </summary>
        public const string Legal = "Legal";

        /// <summary>
        /// Environmental/Sustainability questions
        /// </summary>
        public const string Environmental = "Environmental";

        /// <summary>
        /// Quality assurance questions
        /// </summary>
        public const string Quality = "Quality";

        /// <summary>
        /// Security related questions
        /// </summary>
        public const string Security = "Security";
    }
}
