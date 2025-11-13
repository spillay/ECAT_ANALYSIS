using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace Nop.Plugin.SITA.ECatalogue.Models.Validation;
public  class BudgetValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        string data = value.ToString();
        if (string.IsNullOrEmpty(data))
        {
            return new ValidationResult(ErrorMessage ?? "The budget value must be greater than 0.");
        }
        data = data.Trim();
        var num = decimal.Parse(data);
        if (num is decimal decimalValue && decimalValue > 0)
        {
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage ?? "The budget value must be greater than 0.");
    }
}
