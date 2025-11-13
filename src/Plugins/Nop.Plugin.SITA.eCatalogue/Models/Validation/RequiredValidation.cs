using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ECatalogue.Models.Validation;
public class RequiredValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        string data = value.ToString();
        if (string.IsNullOrEmpty(data) || data == "0")
        {
            return new ValidationResult(ErrorMessage ?? "The field is required");
        }
        else
        {
            return ValidationResult.Success;
        }
    }
}