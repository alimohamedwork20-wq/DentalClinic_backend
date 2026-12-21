using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Pins
{
    public class CreateUpdatePinDto
    {
        public Guid PatientId { get; set; }
        public bool IsUsed { get; set; }
    }
}
