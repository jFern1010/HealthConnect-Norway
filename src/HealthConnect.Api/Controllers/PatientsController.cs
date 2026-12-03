using HealthConnect.Api.DTOs;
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
    public ActionResult<IEnumerable<PatientResponse>> GetAll()
    {
        var patients = _patientService.GetAll().Select(PatientResponse.FromPatient);
        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public ActionResult<PatientResponse> GetById(int id)
    {
        var patient = _patientService.GetById(id);
        if (patient is null)
            return NotFound();
        return Ok(PatientResponse.FromPatient(patient)); 
    }

    [HttpPost]
    public ActionResult<PatientResponse> Create(CreatePatientRequest request)
    {
        var patient = request.ToPatient();
        var created = _patientService.Add(patient);
        var response = PatientResponse.FromPatient(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }
}