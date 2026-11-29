using HealthConnect.Api.Models;

namespace HealthConnect.Api.Services;

public interface IPatientService
{
    List<Patient> GetAll();
    Patient? GetById(int id);

    Patient Add(Patient patient);
}