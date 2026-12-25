using System;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.DoctorAvailabilities
{
    public class DoctorAvailabilityDto : FullAuditedEntityDto<Guid>
    {
        public Guid DoctorId { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public DayOFWeekEnum Day { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
