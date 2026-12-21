using DentalClinic.Specialties;
using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace DentalClinic.Doctors
{
    public class Doctor : FullAuditedAggregateRoot<Guid>
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public GenderEnum Gender { get; set; }
        public Guid SpecialtyId { get; set; }
        public string? Bio { get; set; }
        public Guid UserId { get; set; }
        public Specialty Specialty { get; set; }
        public IdentityUser User { get; set; }


        public Doctor(string FullName, int Age, GenderEnum Gender, Guid SpecialtyId, string? Bio, Guid UserId)
        {
            this.FullName = FullName;
            this.Age = Age;
            this.Gender = Gender;
            this.SpecialtyId = SpecialtyId;
            this.Bio = Bio;
            this.UserId = UserId;
        }
    }
}
