using HealthConnect.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealthConnect.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private static readonly List<Patient> Patients = new List<Patient>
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
    
    [HttpGet]
    public ActionResult<List<Patient>> GetAll()
    {
        return Ok(Patients);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Patient> GetById(int id)
    {
        var patient = Patients.FirstOrDefault(p => p.Id  == id);
        
        if (patient is null)
            return NotFound();
        return Ok(patient); 
    }
}