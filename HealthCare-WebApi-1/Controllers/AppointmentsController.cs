using HealthCare_WebApi_1.Data;
using HealthCare_WebApi_1.DTOs;
using HealthCare_WebApi_1.Models;
using HealthCare_WebApi_1.Data;
using HealthCare_WebApi_1.DTOs;
using HealthCare_WebApi_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthCare_WebApi_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly HealthCareDbContext _context;

        public AppointmentsController(HealthCareDbContext context)
        {
            _context = context;
        }

        // GET: api/appointments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
        {
            var appointments = await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new AppointmentDto
                {
                    PatientId = a.PatientId,
                    PatientName = a.Patient.Name,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor.Name,
                    AppointmentDate = a.AppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // GET: api/appointments/1/2
        [HttpGet("{patientId:int}/{doctorId:int}")]
        public async Task<ActionResult<AppointmentDto>> GetById(int patientId, int doctorId)
        {
            var appointment = await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.PatientId == patientId && a.DoctorId == doctorId);

            if (appointment is null)
                return NotFound(new { Message = $"Appointment for Patient {patientId} with Doctor {doctorId} was not found." });

            var dto = new AppointmentDto
            {
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient.Name,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor.Name,
                AppointmentDate = appointment.AppointmentDate
            };

            return Ok(dto);
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto dto)
        {
            var patient = await _context.Patients.FindAsync(dto.PatientId);
            if (patient is null)
                return BadRequest(new { Message = $"Patient with ID {dto.PatientId} does not exist." });

            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
            if (doctor is null)
                return BadRequest(new { Message = $"Doctor with ID {dto.DoctorId} does not exist." });

            bool exists = await _context.Appointments
                .AnyAsync(a => a.PatientId == dto.PatientId && a.DoctorId == dto.DoctorId);
            if (exists)
                return Conflict(new { Message = "An appointment between this patient and doctor already exists." });

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate
            };

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            var result = new AppointmentDto
            {
                PatientId = appointment.PatientId,
                PatientName = patient.Name,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor.Name,
                AppointmentDate = appointment.AppointmentDate
            };

            return CreatedAtAction(
                nameof(GetById),
                new { patientId = appointment.PatientId, doctorId = appointment.DoctorId },
                result);
        }

        // PUT: api/appointments/1/2
        [HttpPut("{patientId:int}/{doctorId:int}")]
        public async Task<IActionResult> Update(int patientId, int doctorId, [FromBody] UpdateAppointmentDto dto)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.PatientId == patientId && a.DoctorId == doctorId);

            if (appointment is null)
                return NotFound(new { Message = $"Appointment for Patient {patientId} with Doctor {doctorId} was not found." });

            appointment.AppointmentDate = dto.AppointmentDate;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/appointments/1/2
        [HttpDelete("{patientId:int}/{doctorId:int}")]
        public async Task<IActionResult> Delete(int patientId, int doctorId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.PatientId == patientId && a.DoctorId == doctorId);

            if (appointment is null)
                return NotFound(new { Message = $"Appointment for Patient {patientId} with Doctor {doctorId} was not found." });

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}