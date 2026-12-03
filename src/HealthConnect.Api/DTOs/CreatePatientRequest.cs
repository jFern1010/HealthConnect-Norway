using HealthConnect.Api.Models;

namespace HealthConnect.Api.DTOs;

public record CreatePatientRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Gender { get; init; }
    public DateOnly DateOfBirth { get; init; }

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