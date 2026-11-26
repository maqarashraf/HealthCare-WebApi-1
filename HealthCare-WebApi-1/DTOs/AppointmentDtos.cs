using System.ComponentModel.DataAnnotations;

namespace HealthCare_WebApi_1.DTOs
{
    public class AppointmentDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
    }

    public class CreateAppointmentDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }

    public class UpdateAppointmentDto
    {
        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}