using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.Patients
{
    public class GetPatientsInputDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public GenderEnum? Gender { get; set; }
    }
}
