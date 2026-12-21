using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.Patients
{
    public class PatientDto : FullAuditedEntityDto<Guid>
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public GenderEnum Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Guid UserId { get; set; }
    }
}
