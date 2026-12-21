using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using DentalClinic.Specialties;

namespace DentalClinic.Doctors
{
    public class DoctorDto : FullAuditedEntityDto<Guid>
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public int Age { get; set; }
        public GenderEnum Gender { get; set; }
        public Guid SpecialtyId { get; set; }
        public string SpecialtyTitle { get; set; }
        public string? Bio { get; set; }
        public Guid? UserId { get; set; }
    }
}
