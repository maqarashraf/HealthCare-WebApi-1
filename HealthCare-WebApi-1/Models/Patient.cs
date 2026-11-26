namespace HealthCare_WebApi_1.Models
{
   
        public class Patient
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }

            public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
        }
    
}
