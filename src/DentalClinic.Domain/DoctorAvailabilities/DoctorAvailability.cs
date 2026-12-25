using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace DentalClinic.DoctorAvailabilities
{
    public class DoctorAvailability : FullAuditedAggregateRoot<Guid>
    {
        public Guid DoctorId { get; private set; }
        public TimeSpan FromTime { get; private set; }
        public TimeSpan ToTime { get; private set; }
        public DayOFWeekEnum Day { get; private set; }
        public bool IsActive { get; set; } = true;
        public DoctorAvailability(Guid doctorId, TimeSpan fromTime, TimeSpan toTime, DayOFWeekEnum day)
        {
            if (FromTime >= ToTime) throw new ArgumentException("FromTime must be befor ToTime.");
            DoctorId = doctorId;
            FromTime = fromTime;
            ToTime = toTime;
            Day = day;
        }
        protected DoctorAvailability()
        {
            
        }
    }
}
