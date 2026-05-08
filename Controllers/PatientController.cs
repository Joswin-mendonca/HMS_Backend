using Hospital_Management.Data;
using Hospital_Management.DTOs;
using Hospital_Management.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace Hospital_Management.Controllers
{
    [Authorize(Roles = "Admin,Patient")]
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        // =========================================
        // ADD PATIENT
        // =========================================

        [HttpPost]
        public IActionResult AddPatient(PatientDto dto)
        {
            // GET LOGGED-IN USER ID
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value
            );

            var patient = new Patient
            {
                Name = dto.Name,
                Age = dto.Age,
                Gender = dto.Gender,
                Contact = dto.Contact,
                UserId = userId
            };

            _context.Patients.Add(patient);

            _context.SaveChanges();

            return Ok(patient);
        }

        // =========================================
        // GET PATIENTS
        // ADMIN -> ALL
        // PATIENT -> OWN ONLY
        // =========================================

        [HttpGet]
        public IActionResult GetAllPatients()
        {
            var role =
                User.FindFirst(
                    ClaimTypes.Role
                )?.Value;

            // ADMIN -> ALL PATIENTS
            if (role == "Admin")
            {
                var allPatients =
                    _context.Patients.ToList();

                return Ok(allPatients);
            }

            // PATIENT -> ONLY OWN PATIENTS
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value
            );

            var patients =
                _context.Patients
                    .Where(p => p.UserId == userId)
                    .ToList();

            return Ok(patients);
        }

        // =========================================
        // GET SINGLE PATIENT
        // =========================================

        [HttpGet("{id}")]
        public IActionResult GetPatient(int id)
        {
            var patient =
                _context.Patients.Find(id);

            if (patient == null)
            {
                return NotFound(
                    "Patient not found"
                );
            }

            return Ok(patient);
        }

        // =========================================
        // DELETE PATIENT
        // ADMIN ONLY
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeletePatient(int id)
        {
            var patient =
                _context.Patients.Find(id);

            if (patient == null)
            {
                return NotFound(
                    "Patient not found"
                );
            }

            _context.Patients.Remove(patient);

            _context.SaveChanges();

            return Ok(
                "Patient deleted successfully"
            );
        }
    }
}