using System.Security.Claims;

using Hospital_Management.Data;
using Hospital_Management.DTOs;
using Hospital_Management.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/billing")]
    public class BillingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BillingController(AppDbContext context)
        {
            _context = context;
        }

        // =========================================
        // CREATE BILL
        // ADMIN ONLY
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CreateBill(BillingDto dto)
        {
            var bill = new Billing
            {
                AppointmentId = dto.AppointmentId,
                Amount = dto.Amount,
                PaymentStatus = "Pending"
            };

            _context.Billings.Add(bill);

            _context.SaveChanges();

            return Ok(bill);
        }

        // =========================================
        // GET ALL BILLS
        // ADMIN ONLY
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAllBills()
        {
            var bills = _context.Billings
                .ToList();

            return Ok(bills);
        }

        // =========================================
        // PATIENT -> OWN BILLS
        // =========================================

        [Authorize(Roles = "Patient")]
        [HttpGet("my")]
        public IActionResult MyBills()
        {
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value
            );

            // GET PATIENT OF LOGGED USER
            var patient = _context.Patients
                .FirstOrDefault(
                    p => p.UserId == userId
                );

            if (patient == null)
            {
                return Ok(
                    new List<Billing>()
                );
            }

            // GET APPOINTMENTS OF PATIENT
            var appointmentIds =
                _context.Appointments
                    .Where(a =>
                        a.PatientId == patient.Id
                    )
                    .Select(a =>
                        a.AppointmentId
                    )
                    .ToList();

            // GET BILLS OF APPOINTMENTS
            var bills = _context.Billings
                .Where(b =>
                    appointmentIds.Contains(
                        b.AppointmentId
                    )
                )
                .ToList();

            return Ok(bills);
        }

        // =========================================
        // PAYMENT
        // PATIENT ONLY
        // =========================================

        [Authorize(Roles = "Patient")]
        [HttpPut("payment/{billId}")]
        public IActionResult Pay(int billId)
        {
            var bill =
                _context.Billings.Find(billId);

            if (bill == null)
            {
                return NotFound(
                    "Bill not found"
                );
            }

            bill.PaymentStatus = "Paid";

            _context.SaveChanges();

            return Ok(
                "Payment Successful"
            );
        }

        // =========================================
        // DELETE BILL
        // ADMIN ONLY
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpDelete("{billId}")]
        public IActionResult DeleteBill(int billId)
        {
            var bill =
                _context.Billings.Find(billId);

            if (bill == null)
            {
                return NotFound(
                    "Bill not found"
                );
            }

            _context.Billings.Remove(bill);

            _context.SaveChanges();

            return Ok(
                "Bill deleted successfully"
            );
        }
    }
}