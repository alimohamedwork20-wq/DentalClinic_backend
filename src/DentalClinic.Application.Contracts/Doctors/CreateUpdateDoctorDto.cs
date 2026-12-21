using System;

namespace DentalClinic.Doctors
{
    public class CreateUpdateDoctorDto
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? PhoneNumber { get; set; }
        public int Age { get; set; }
        public GenderEnum Gender { get; set; }
        public Guid SpecialtyId { get; set; }
        public string? Bio { get; set; }
    }
}
