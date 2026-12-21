using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Doctors
{
    public class ResetPasswordTokenDto
    {
        public Guid UserId { get; set; }
        public string ResetToken { get; set; }
    }
}
