using HealthConnect.Api.Models;

namespace HealthConnect.Api.Services;

public class InMemoryPatientService : IPatientService
{
    private readonly List<Patient> _patients = new List<Patient>
    {
        new Patient
        {
            Id = 1, FirstName = "Kari", LastName = "Nordmann", DateOfBirth = new DateOnly(1985, 3, 12),
            Gender = "female"
        },
        new Patient
        {
            Id = 2, FirstName = "Ola", LastName = "Nordmann", DateOfBirth = new DateOnly(1952, 7, 30), Gender = "male"
        },
        new Patient
        {
            Id = 3, FirstName = "Sigrid", LastName = "Hansen", DateOfBirth = new DateOnly(2001, 11, 5),
            Gender = "female"
        }
    };

    public List<Patient> GetAll() =>  _patients;

    public Patient? GetById(int id) => _patients.FirstOrDefault(p => p.Id == id);


    public Patient Add(Patient patient)
    {
        patient.Id = _patients.Count == 0 ? 1 : _patients.Max(p => p.Id) + 1;
        _patients.Add(patient);
        return patient;
    }
}