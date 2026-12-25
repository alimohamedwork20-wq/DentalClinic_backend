using System;

namespace DentalClinic.DoctorAvailabilities
{
    public class CreateUpdateDoctorAvailabilityDto
    {
        public Guid DoctorId { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public DayOFWeekEnum Day { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
