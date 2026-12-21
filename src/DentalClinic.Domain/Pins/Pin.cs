using DentalClinic.Patients;
using System;
using Volo.Abp.Domain.Entities.Auditing;
namespace DentalClinic.Pins
{
    public class Pin : FullAuditedEntity<Guid>
    {
        public string PinCode { get; private set; } = Guid.NewGuid().ToString();
        public Guid PatientId { get; set; }
        public bool IsUsed { get; set; } = false;
        public Pin(Guid PatientId)
        {
            this.PatientId = PatientId;
        }
    }
}
