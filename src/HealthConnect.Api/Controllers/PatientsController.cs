using HealthConnect.Api.Models;
using HealthConnect.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthConnect.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }
    
    [HttpGet]
    public ActionResult<List<Patient>> GetAll()
    {
        return Ok(_patientService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Patient> GetById(int id)
    {
        var patient = _patientService.GetById(id);
        if (patient is null)
            return NotFound();
        return Ok(patient); 
    }

    [HttpPost]
    public ActionResult<Patient> Create(Patient patient)
    {
        var created = _patientService.Add(patient);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, patient);
    }
}