using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Patients
{
    public class CreateUpdatePatientDto
    {
        public string FullName { get; set; }    
        public string Phone { get; set; }
        public string? Address { get; set; }
        public GenderEnum Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
