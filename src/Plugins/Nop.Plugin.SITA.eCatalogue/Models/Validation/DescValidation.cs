using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ECatalogue.Models.Validation;
public class DescValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        string data = value.ToString();
        if (string.IsNullOrEmpty(data))
        {
            return new ValidationResult(ErrorMessage ?? "The description must be 10 characters or more.");
        }
        data = data.Trim();
        if (data.Length > 10)
        {
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage ?? "The description must be 10 characters or more.");
    }
}