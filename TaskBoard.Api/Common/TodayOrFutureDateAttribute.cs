using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.Common;

[AttributeUsage(AttributeTargets.Property)]
public sealed class TodayOrFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is DateTime dateValue && dateValue.Date >= DateTime.UtcNow.Date)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "The date must be today or in the future.");
    }
}
