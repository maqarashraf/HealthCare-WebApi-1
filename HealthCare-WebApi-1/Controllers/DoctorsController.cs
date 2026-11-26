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
    public class DoctorsController : ControllerBase
    {
        private readonly HealthCareDbContext _context;

        public DoctorsController(HealthCareDbContext context)
        {
            _context = context;
        }

        // GET: api/doctors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll()
        {
            var doctors = await _context.Doctors
                .AsNoTracking()
                .Select(d => new DoctorDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization
                })
                .ToListAsync();

            return Ok(doctors);
        }

        // GET: api/doctors/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDto>> GetById(int id)
        {
            var doctor = await _context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return NotFound(new { Message = $"Doctor with ID {id} was not found." });

            var dto = new DoctorDto
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization
            };

            return Ok(dto);
        }

        // POST: api/doctors
        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorDto dto)
        {
            var doctor = new Doctor
            {
                Name = dto.Name,
                Specialization = dto.Specialization
            };

            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();

            var result = new DoctorDto
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization
            };

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, result);
        }

        // PUT: api/doctors/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor is null)
                return NotFound(new { Message = $"Doctor with ID {id} was not found." });

            doctor.Name = dto.Name;
            doctor.Specialization = dto.Specialization;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/doctors/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor is null)
                return NotFound(new { Message = $"Doctor with ID {id} was not found." });

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}