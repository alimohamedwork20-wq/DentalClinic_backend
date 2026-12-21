using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;

namespace DentalClinic.Verifications
{
    public class Verification : FullAuditedEntity<Guid>
    {
        public Guid? PatientId { get; private set; }

        public Guid? UserId { get; private set; }

        public VerificationTypeEnum Type { get; private set; }

        public string CodeHash { get; private set; }

        public DateTime ExpirationTime { get; private set; }

        public bool IsUsed { get; private set; }

        protected Verification()
        {
        }

        #region Constructor
        public Verification(Guid id,Guid? patientId,Guid? userId,VerificationTypeEnum type,string codeHash,DateTime expirationTime) : base(id)
        {
            PatientId = patientId;
            UserId = userId;
            Type = type;
            CodeHash = codeHash;
            ExpirationTime = expirationTime;
            IsUsed = false;
        }
        #endregion
        
        public void MarkAsUsed()
        {
            IsUsed = true;
        }
    }
}
