using System.Security.Claims;

using Microsoft.EntityFrameworkCore;

using Hospital_Management.Data;
using Hospital_Management.DTOs;
using Hospital_Management.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        // =========================================
        // CREATE APPOINTMENT
        // ADMIN + PATIENT
        // =========================================

        [Authorize(Roles = "Patient,Admin")]
        [HttpPost]
        public IActionResult Book(AppointmentDto dto)
        {
            // 30 MIN SLOT
            var appointmentStart =
                dto.DateTime;

            var appointmentEnd =
                dto.DateTime.AddMinutes(30);

            // COLLISION CHECK
            // IGNORE COMPLETED APPOINTMENTS
            var exists =
                _context.Appointments.Any(x =>

                    x.Status != "Completed" &&

                    x.DoctorId == dto.DoctorId &&

                    appointmentStart <
                        x.DateTime.AddMinutes(30) &&

                    appointmentEnd >
                        x.DateTime
                );

            if (exists)
            {
                return BadRequest(
                    "Doctor already booked for this slot"
                );
            }

            var appointment =
                new Appointment
                {
                    PatientId =
                        dto.PatientId,

                    DoctorId =
                        dto.DoctorId,

                    DateTime =
                        dto.DateTime,

                    Status =
                        "Scheduled"
                };

            _context.Appointments.Add(
                appointment
            );

            _context.SaveChanges();

            return Ok(appointment);
        }

        // =========================================
        // GET ALL APPOINTMENTS
        // FOR SLOT CHECKING
        // =========================================

        [Authorize]
        [HttpGet("all")]
        public IActionResult GetAllAppointments()
        {
            var appointments =
                _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .ToList();

            return Ok(appointments);
        }

        // =========================================
        // VIEW ALL APPOINTMENTS
        // ADMIN + DOCTOR
        // =========================================

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet]
        public IActionResult GetAppointments()
        {
            var appointments =
                _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .ToList();

            return Ok(appointments);
        }

        // =========================================
        // PATIENT VIEW OWN APPOINTMENTS
        // =========================================

        [Authorize(Roles = "Patient")]
        [HttpGet("my")]
        public IActionResult MyAppointments()
        {
            var userId =
                int.Parse(
                    User.FindFirst("UserId")!.Value
                );

            // GET ALL PATIENT IDS OF THIS USER
            var patientIds =
                _context.Patients
                    .Where(p => p.UserId == userId)
                    .Select(p => p.Id)
                    .ToList();

            if (!patientIds.Any())
            {
                return Ok(
                    new List<Appointment>()
                );
            }

            // GET APPOINTMENTS FOR ALL PATIENTS
            var appointments =
                _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .Where(
                        a => patientIds.Contains(a.PatientId)
                    )
                    .ToList();

            return Ok(appointments);
        }

        // =========================================
        // RESCHEDULE
        // ADMIN + DOCTOR
        // =========================================

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("reschedule")]
        public IActionResult Reschedule(
            int appointmentId,
            DateTime newDateTime
        )
        {
            var appointment =
                _context.Appointments.Find(
                    appointmentId
                );

            if (appointment == null)
            {
                return NotFound(
                    "Appointment not found"
                );
            }

            var newStart =
                newDateTime;

            var newEnd =
                newDateTime.AddMinutes(30);

            var exists =
                _context.Appointments.Any(x =>

                    x.AppointmentId !=
                        appointmentId &&

                    x.Status !=
                        "Completed" &&

                    x.DoctorId ==
                        appointment.DoctorId &&

                    newStart <
                        x.DateTime.AddMinutes(30) &&

                    newEnd >
                        x.DateTime
                );

            if (exists)
            {
                return BadRequest(
                    "Doctor already booked for this slot"
                );
            }

            appointment.DateTime =
                newDateTime;

            appointment.Status =
                "Rescheduled";

            _context.SaveChanges();

            return Ok(appointment);
        }

        // =========================================
        // UPDATE STATUS
        // =========================================

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("status")]
        public IActionResult UpdateStatus(
            int appointmentId,
            string status
        )
        {
            var appointment =
                _context.Appointments.Find(
                    appointmentId
                );

            if (appointment == null)
            {
                return NotFound(
                    "Appointment not found"
                );
            }

            var allowedStatuses =
                new[]
                {
                    "Scheduled",
                    "Pending",
                    "Completed",
                    "Rescheduled"
                };

            if (
                !allowedStatuses.Contains(
                    status
                )
            )
            {
                return BadRequest(
                    "Invalid status"
                );
            }

            appointment.Status =
                status;

            _context.SaveChanges();

            return Ok(appointment);
        }

        // =========================================
        // DELETE APPOINTMENT
        // =========================================

        [Authorize(Roles = "Patient,Admin")]
        [HttpDelete("{appointmentId}")]
        public IActionResult Delete(
            int appointmentId
        )
        {
            var appointment =
                _context.Appointments.Find(
                    appointmentId
                );

            if (appointment == null)
            {
                return NotFound(
                    "Appointment not found"
                );
            }

            var role =
                User.FindFirst(
                    ClaimTypes.Role
                )?.Value;

            // ADMIN DELETE
            if (role == "Admin")
            {
                _context.Appointments.Remove(
                    appointment
                );

                _context.SaveChanges();

                return Ok(
                    "Appointment deleted"
                );
            }

            // PATIENT DELETE OWN ONLY
            var userId =
                int.Parse(
                    User.FindFirst("UserId")!.Value
                );

            var patient =
                _context.Patients
                    .FirstOrDefault(
                        p => p.UserId == userId
                    );

            if (patient == null)
            {
                return Unauthorized(
                    "Patient not found"
                );
            }

            if (
                appointment.PatientId !=
                patient.Id
            )
            {
                return Unauthorized(
                    "Cannot delete others appointment"
                );
            }

            _context.Appointments.Remove(
                appointment
            );

            _context.SaveChanges();

            return Ok(
                "Appointment deleted"
            );
        }
    }
}