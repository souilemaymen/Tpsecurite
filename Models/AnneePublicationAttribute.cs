using System.ComponentModel.DataAnnotations;

namespace tpsecurite.Models;

[AttributeUsage(AttributeTargets.Property)]
public class AnneePublicationAttribute : ValidationAttribute
{
    public const int Minimum = 1000;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;

        var max = DateTime.Now.Year;
        if (value is int annee && annee >= Minimum && annee <= max)
            return ValidationResult.Success;

        return new ValidationResult($"L'année doit être comprise entre {Minimum} et {max}.");
    }
}