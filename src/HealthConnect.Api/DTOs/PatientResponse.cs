using HealthConnect.Api.Models;

namespace HealthConnect.Api.DTOs;

public record PatientResponse
{
    public int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Gender { get; init; }
    public DateOnly DateOfBirth { get; init; }

    public static PatientResponse FromPatient(Patient patient)
    {
        return new PatientResponse
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            Gender = patient.Gender,
            DateOfBirth = patient.DateOfBirth,
        };
    }
}