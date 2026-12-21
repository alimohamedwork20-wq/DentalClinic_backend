using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace DentalClinic.Patients
{
    public class Patient : FullAuditedAggregateRoot<Guid>
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public GenderEnum Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Guid? UserId { get; set; }
        public Patient(string FullName, string Phone, string? Address, GenderEnum Gender, DateTime? DateOfBirth, Guid? UserId)
        {
            this.FullName = FullName;
            this.Phone = Phone;
            this.Address = Address;
            this.Gender = Gender;
            this.DateOfBirth = DateOfBirth;
            this.UserId = UserId;
        }
        protected Patient() { }
    }
}
