using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.Doctors
{
    public class GetDoctorsInputDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public Guid? SpecialtyId { get; set; }
        public GenderEnum? Gender { get; set; }
    }
}
