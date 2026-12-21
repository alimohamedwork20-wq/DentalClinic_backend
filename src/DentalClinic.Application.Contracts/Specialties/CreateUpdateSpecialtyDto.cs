using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Specialties
{
    public class CreateUpdateSpecialtyDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public TimeSpan Duration { get; set; } = TimeSpan.Zero;
    }
}
