using DentalClinic.Pins;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Patients
{
    public class PatientCreationResultDto
    {
        public PatientDto Patient { get; set; }
        public PinDto Pin { get; set; }

    }
}
