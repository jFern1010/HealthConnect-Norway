using System.ComponentModel.DataAnnotations;
using HealthConnect.Api.Models;

namespace HealthConnect.Api.DTOs;

public record CreatePatientRequest : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public required string FirstName { get; init; }
    [Required]
    [StringLength(100)]
    public required string LastName { get; init; }
    [Required]
    [AllowedValues("male", "female","other", "unknown",
        ErrorMessage = "Gender must be one of: male, female, other, unknown")]
    public required string Gender { get; init; }
    public required DateOnly DateOfBirth { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (DateOfBirth > today)
        {
            yield return new ValidationResult(
                "Date of birth cannot be in the future.",
                [nameof(DateOfBirth)]);
        }

        if (DateOfBirth < new DateOnly(1900, 01, 01))
        {
            yield return new ValidationResult(
                "Date of birth must be on or after 1900-01-01.",
                [nameof(DateOfBirth)]);
        }
    }
    public Patient ToPatient()
    {
        return new Patient
        {
            FirstName = FirstName,
            LastName = LastName,
            Gender = Gender,
            DateOfBirth = DateOfBirth,
        };
    }
}