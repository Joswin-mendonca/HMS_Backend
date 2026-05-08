using Hospital_Management.Data;
using Hospital_Management.DTOs;
using Hospital_Management.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        // ADMIN ONLY
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddDoctor(DoctorDto dto)
        {
            var doctor = new Doctor
            {
                Name = dto.Name,
                Specialization = dto.Specialization,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime
            };

            _context.Doctors.Add(doctor);

            _context.SaveChanges();

            return Ok(doctor);
        }

        // ADMIN + PATIENT + DOCTOR
        [Authorize(Roles = "Admin,Doctor,Patient")]
        [HttpGet]
        public IActionResult GetDoctors()
        {
            return Ok(_context.Doctors.ToList());
        }

        // ADMIN ONLY
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteDoctor(int id)
        {
            var doctor = _context.Doctors.Find(id);

            if (doctor == null)
                return NotFound("Doctor not found");

            _context.Doctors.Remove(doctor);

            _context.SaveChanges();

            return Ok("Doctor deleted successfully");
        }
    }
}