using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Models;
using Nop.Plugin.SITA.ECatalogue.Models.Validation;
using Nop.Web.Models.ShoppingCart;


namespace Nop.Plugin.SITA.ECatalogue.Models;


public class RFQCartModel
{
    public ShoppingCartModel ShoppingCartModel { get; set; }
    public Dictionary<string,string> DefaultValues { get; set; } = new Dictionary<string, string>();
    public List<SitaRFQPreferentialGoals> SitaRFQPreferentialGoals { get; set; }

    public List<System.ComponentModel.DataAnnotations.ValidationResult> ValidationResults { get; set; }
    public string SaveMessage { get; set; }
    public int RfqId { get; set; }
    public string RfqNumber { get; set; }

    // Manage Save, Edit, Delete,Publish  buttons visibility
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanSave { get; set; }
    public bool CanPublish { get; set; }

    // Model Validation
    [BudgetValidation(ErrorMessage = "Budget must be greater than 0.")]
    public string ApprovedBudget => this.DefaultValues.TryGetValue("ApprovedBudget", out var value) ? value : "";
    [RequiredValidation(ErrorMessage = "Validity Period must be selected")]
    public string ValidPeriod => this.DefaultValues.TryGetValue("ValidPeriod", out var value) ? value : "";
    [RequiredValidation(ErrorMessage = "Supplier Province must be selected")]
    public string SupplierProvince => this.DefaultValues.TryGetValue("SupplierProvince", out var value) ? value : "";
    [Required]
    public string BriefingSession => this.DefaultValues.TryGetValue("BriefingSession", out var value) ? value : "";
    [Required]
    public string PublicationDate => this.DefaultValues.TryGetValue("PublicationDate", out var value) ? value : "";
    [Required]
    public string ClosingDate => this.DefaultValues.TryGetValue("ClosingDate", out var value) ? value : "";
    
    [DescValidation(ErrorMessage = "Description must be longer than 10 characters")]
    public string RFQDescription => this.DefaultValues.TryGetValue("RFQDescription", out string value) ? value : "";
   
    public string SpecialCondition => this.DefaultValues.TryGetValue("SpecialCondition", out string value) ? value : "";
    [Required]
    public string RfqIdStr => this.DefaultValues.TryGetValue("RfqId", out var value) ? value : "0";
    [Required]
    public string RfqNumberStr => this.DefaultValues.TryGetValue("RfqNumber", out var value) ? value : "";

}
