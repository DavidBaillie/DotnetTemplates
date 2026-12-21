using System.ComponentModel.DataAnnotations;

namespace ExampleTemplate.Domain.Validation;

public sealed class NotEmptyStringAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
        => IsValid(value, new ValidationContext(value ?? new object())) == ValidationResult.Success;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || value is not string stringValue || string.IsNullOrWhiteSpace(stringValue))
            return new ValidationResult("String cannot be empty.");

        return ValidationResult.Success;
    }
}