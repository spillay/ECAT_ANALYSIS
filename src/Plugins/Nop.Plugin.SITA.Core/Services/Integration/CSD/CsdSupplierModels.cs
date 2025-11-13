using System.Xml.Serialization;

namespace Nop.Plugin.SITA.Core.Services.Integration.CSD
{
    /// <summary>
    /// CSD Supplier Details Response Model
    /// </summary>
    [XmlRoot("SupplierDetailsFull")]
    public class CsdSupplierDetails
    {
        [XmlElement("SupplierIdentificationDetails")]
        public SupplierIdentificationDetails IdentificationDetails { get; set; }

        [XmlElement("SupplierContactDetails")]
        public SupplierContactDetails ContactDetails { get; set; }

        [XmlElement("SupplierAddressDetails")]
        public SupplierAddressDetails AddressDetails { get; set; }

        [XmlElement("SupplierBankingDetails")]
        public SupplierBankingDetails BankingDetails { get; set; }

        [XmlElement("SupplierTaxDetails")]
        public SupplierTaxDetails TaxDetails { get; set; }

        [XmlElement("SupplierDirectorDetails")]
        public SupplierDirectorDetails DirectorDetails { get; set; }

        [XmlElement("SupplierAssociationDetails")]
        public SupplierAssociationDetails AssociationDetails { get; set; }

        [XmlElement("SupplierCommodityDetails")]
        public SupplierCommodityDetails CommodityDetails { get; set; }

        [XmlElement("SupplierAccreditationDetails")]
        public SupplierAccreditationDetails AccreditationDetails { get; set; }

        [XmlElement("SupplierBBBEEDetails")]
        public SupplierBBBEEDetails BBBEEDetails { get; set; }
    }

    public class SupplierIdentificationDetails
    {
        [XmlElement("UniqueRegistrationReferenceNumber")]
        public string UniqueRegistrationReferenceNumber { get; set; }

        [XmlElement("SupplierNumber")]
        public string SupplierNumber { get; set; }

        [XmlElement("SupplierInactiveReason")]
        public string SupplierInactiveReason { get; set; }

        [XmlElement("SupplierInactiveDate")]
        public DateTime SupplierInactiveDate { get; set; }

        [XmlElement("IsAssociated")]
        public bool IsAssociated { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlElement("SupplierTypeCode")]
        public string SupplierTypeCode { get; set; }

        [XmlElement("SupplierTypeName")]
        public string SupplierTypeName { get; set; }

        [XmlElement("LegalName")]
        public string LegalName { get; set; }

        [XmlElement("TradingName")]
        public string TradingName { get; set; }

        [XmlElement("SAIDNumber")]
        public string SAIDNumber { get; set; }

        [XmlElement("SACompanyNumber")]
        public string SACompanyNumber { get; set; }

        [XmlElement("RegistrationDate")]
        public DateTime RegistrationDate { get; set; }

        [XmlElement("BusinessStatusCode")]
        public string BusinessStatusCode { get; set; }

        [XmlElement("BusinessStatusName")]
        public string BusinessStatusName { get; set; }

        [XmlElement("BusinessStatusLastVerificationDate")]
        public DateTime BusinessStatusLastVerificationDate { get; set; }

        [XmlElement("CountryOfOriginCode")]
        public string CountryOfOriginCode { get; set; }

        [XmlElement("CountryOfOriginName")]
        public string CountryOfOriginName { get; set; }

        [XmlArray("SupplierFlags")]
        [XmlArrayItem("SupplierFlag")]
        public List<SupplierFlag> SupplierFlags { get; set; } = new List<SupplierFlag>();

        [XmlElement("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [XmlElement("EditDate")]
        public DateTime EditDate { get; set; }
    }

    public class SupplierFlag
    {
        [XmlElement("SupplierFlagType")]
        public string SupplierFlagType { get; set; }

        [XmlElement("SupplierFlagDescription")]
        public string SupplierFlagDescription { get; set; }

        [XmlElement("SupplierFlagValue")]
        public bool SupplierFlagValue { get; set; }

        [XmlElement("SupplierFlagDetails")]
        public string SupplierFlagDetails { get; set; }

        [XmlElement("SupplierFlagLastVerificationDate")]
        public DateTime SupplierFlagLastVerificationDate { get; set; }
    }

    public class SupplierContactDetails
    {
        [XmlArray("SupplierContacts")]
        [XmlArrayItem("MasterSupplierContactDetail")]
        public List<MasterSupplierContactDetail> SupplierContacts { get; set; } = new List<MasterSupplierContactDetail>();
    }

    public class MasterSupplierContactDetail
    {
        [XmlElement("ContactID")]
        public int ContactID { get; set; }

        [XmlElement("ContactTypeCode")]
        public string ContactTypeCode { get; set; }

        [XmlElement("ContactTypeName")]
        public string ContactTypeName { get; set; }

        [XmlElement("IsPreferred")]
        public bool IsPreferred { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Surname")]
        public string Surname { get; set; }

        [XmlElement("SAIDNumber")]
        public string SAIDNumber { get; set; }

        [XmlElement("EmailAddress")]
        public string EmailAddress { get; set; }

        [XmlElement("CellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [XmlElement("TelephoneNumber")]
        public string TelephoneNumber { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }
    }

    public class SupplierAddressDetails
    {
        [XmlArray("SupplierAddressList")]
        [XmlArrayItem("MasterSupplierAddress")]
        public List<MasterSupplierAddress> SupplierAddressList { get; set; } = new List<MasterSupplierAddress>();
    }

    public class MasterSupplierAddress
    {
        [XmlElement("AddressID")]
        public int AddressID { get; set; }

        [XmlElement("IsPreferred")]
        public bool IsPreferred { get; set; }

        [XmlElement("AddressTypeCode")]
        public string AddressTypeCode { get; set; }

        [XmlElement("AddressTypeName")]
        public string AddressTypeName { get; set; }

        [XmlElement("AddressLine1")]
        public string AddressLine1 { get; set; }

        [XmlElement("AddressLine2")]
        public string AddressLine2 { get; set; }

        [XmlElement("CountryCode")]
        public string CountryCode { get; set; }

        [XmlElement("CountryName")]
        public string CountryName { get; set; }

        [XmlElement("ProvinceCode")]
        public string ProvinceCode { get; set; }

        [XmlElement("ProvinceName")]
        public string ProvinceName { get; set; }

        [XmlElement("CityName")]
        public string CityName { get; set; }

        [XmlElement("PostalCode")]
        public string PostalCode { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }
    }

    public class SupplierBankingDetails
    {
        [XmlArray("BankAccountList")]
        [XmlArrayItem("MasterBankAccountDetail")]
        public List<MasterBankAccountDetail> BankAccountList { get; set; } = new List<MasterBankAccountDetail>();
    }

    public class MasterBankAccountDetail
    {
        [XmlElement("IsPreferred")]
        public bool IsPreferred { get; set; }

        [XmlElement("BankAccountID")]
        public int BankAccountID { get; set; }

        [XmlElement("AccountHolder")]
        public string AccountHolder { get; set; }

        [XmlElement("BankAccountStatusCode")]
        public string BankAccountStatusCode { get; set; }

        [XmlElement("BankAccountStatusName")]
        public string BankAccountStatusName { get; set; }

        [XmlElement("BankName")]
        public string BankName { get; set; }

        [XmlElement("AccountNumber")]
        public string AccountNumber { get; set; }
    }

    public class SupplierTaxDetails
    {
        [XmlElement("IncomeTaxNumber")]
        public string IncomeTaxNumber { get; set; }

        [XmlElement("VATNumber")]
        public string VATNumber { get; set; }

        [XmlElement("PAYENumber")]
        public string PAYENumber { get; set; }

        [XmlElement("IsValidCertificate")]
        public bool IsValidCertificate { get; set; }

        [XmlElement("IsNewTaxPayer")]
        public bool IsNewTaxPayer { get; set; }

        [XmlElement("TaxClearanceCertificateExpiryDate")]
        public DateTime TaxClearanceCertificateExpiryDate { get; set; }

        [XmlElement("IsRegistered")]
        public bool IsRegistered { get; set; }

        [XmlElement("LastVerificationDate")]
        public DateTime LastVerificationDate { get; set; }

        [XmlElement("ValidationResponse")]
        public string ValidationResponse { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }
    }

    public class SupplierDirectorDetails
    {
        [XmlArray("SupplierDirectors")]
        [XmlArrayItem("SupplierDirector")]
        public List<SupplierDirector> SupplierDirectors { get; set; } = new List<SupplierDirector>();
    }

    public class SupplierDirector
    {
        [XmlElement("DirectorID")]
        public int DirectorID { get; set; }

        [XmlElement("SAIDNumber")]
        public string SAIDNumber { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Surname")]
        public string Surname { get; set; }

        [XmlElement("AppointmentDate")]
        public DateTime AppointmentDate { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlArray("DirectorFlags")]
        [XmlArrayItem("DirectorFlag")]
        public List<DirectorFlag> DirectorFlags { get; set; } = new List<DirectorFlag>();
    }

    public class DirectorFlag
    {
        [XmlElement("SupplierFlagType")]
        public string SupplierFlagType { get; set; }

        [XmlElement("SupplierFlagDescription")]
        public string SupplierFlagDescription { get; set; }

        [XmlElement("SupplierFlagValue")]
        public bool SupplierFlagValue { get; set; }

        [XmlElement("SupplierFlagDetails")]
        public string SupplierFlagDetails { get; set; }

        [XmlElement("SupplierFlagLastVerificationDate")]
        public DateTime SupplierFlagLastVerificationDate { get; set; }
    }

    public class SupplierAssociationDetails
    {
        [XmlArray("SupplierAssociations")]
        [XmlArrayItem("SupplierAssociation")]
        public List<object> SupplierAssociations { get; set; } = new List<object>();
    }

    public class SupplierCommodityDetails
    {
        [XmlArray("SupplierCommodityList")]
        [XmlArrayItem("SupplierCommodity")]
        public List<SupplierCommodity> SupplierCommodityList { get; set; } = new List<SupplierCommodity>();
    }

    public class SupplierCommodity
    {
        [XmlElement("CommodityGroupID")]
        public int CommodityGroupID { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("NationWide")]
        public bool NationWide { get; set; }

        [XmlElement("ProvinceWide")]
        public bool ProvinceWide { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }
    }

    public class SupplierAccreditationDetails
    {
        // This appears to be empty in the sample, but can be extended as needed
    }

    public class SupplierBBBEEDetails
    {
        [XmlElement("CertificateIssueDate")]
        public DateTime CertificateIssueDate { get; set; }

        [XmlElement("CertificateExpiryDate")]
        public DateTime CertificateExpiryDate { get; set; }

        [XmlElement("BlackOwnership")]
        public decimal BlackOwnership { get; set; }

        [XmlElement("BlackWomanOwnership")]
        public decimal BlackWomanOwnership { get; set; }

        [XmlElement("ValueAddingSupplier")]
        public bool ValueAddingSupplier { get; set; }

        [XmlElement("EmpoweringSupplier")]
        public bool EmpoweringSupplier { get; set; }

        [XmlElement("OwnershipScore")]
        public decimal OwnershipScore { get; set; }

        [XmlElement("ManagementControlScore")]
        public decimal ManagementControlScore { get; set; }

        [XmlElement("EmploymentEquityScore")]
        public decimal EmploymentEquityScore { get; set; }

        [XmlElement("SkillsDevelopmentScore")]
        public decimal SkillsDevelopmentScore { get; set; }

        [XmlElement("PreferentialProcurementScore")]
        public decimal PreferentialProcurementScore { get; set; }

        [XmlElement("EnterpriseDevelopmentScore")]
        public decimal EnterpriseDevelopmentScore { get; set; }

        [XmlElement("SocioEconomicDevelopmentScore")]
        public decimal SocioEconomicDevelopmentScore { get; set; }

        [XmlElement("TotalAnnualTurnoverCode")]
        public string TotalAnnualTurnoverCode { get; set; }

        [XmlElement("TotalAnnualTurnoverName")]
        public string TotalAnnualTurnoverName { get; set; }

        [XmlElement("FinancialYearStartDate")]
        public DateTime FinancialYearStartDate { get; set; }

        [XmlElement("FinancialYearEndDate")]
        public DateTime FinancialYearEndDate { get; set; }
    }

    /// <summary>
    /// Consolidated supplier evaluation result
    /// </summary>
    public class CsdSupplierEvaluationResult
    {
        public string SupplierNumber { get; set; }
        public string LegalName { get; set; }
        public bool IsActive { get; set; }
        public bool IsRegistered { get; set; }

        // Tax Compliance
        public bool IsTaxCompliant { get; set; }
        public bool IsBlacklisted { get; set; }       
        public bool IsTenderDefaulter { get; set; }
        public string TaxComplianceStatus { get; set; }
        public DateTime? TaxClearanceExpiryDate { get; set; }

        // BEE Information
        public bool HasValidBEECertificate { get; set; }
        public DateTime? BEECertificateExpiryDate { get; set; }
        public decimal BlackOwnership { get; set; }
        public decimal BlackWomanOwnership { get; set; }
        public decimal TotalBEEScore { get; set; }

        // Business Status
        public string BusinessStatus { get; set; }
        public DateTime? BusinessStatusLastVerificationDate { get; set; }

        // Flags and Restrictions
        public bool IsRestricted { get; set; }
        public List<string> SupplierFlags { get; set; } = new List<string>();
        public List<string> DirectorFlags { get; set; } = new List<string>();

        // Banking
        public bool HasValidBankAccount { get; set; }

        // Contact Information
        public string PrimaryContactEmail { get; set; }
        public string PrimaryContactPhone { get; set; }

        // Address
        public string PrimaryAddress { get; set; }
        public string Province { get; set; }

        // Verification Dates
        public DateTime? LastVerificationDate { get; set; }
        public DateTime DataRetrievedDate { get; set; } = DateTime.Now;

        // Raw Response for debugging
        public string RawXmlResponse { get; set; }
    }
}
