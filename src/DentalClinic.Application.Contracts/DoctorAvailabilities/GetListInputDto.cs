using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.DoctorAvailabilities
{
    public class GetListInputDto : PagedResultRequestDto
    {
        public Guid DoctorId { get; set; }
        public DateTime Date { get; set; }
        public DayOFWeekEnum? Day { get; set; }
    }
}
