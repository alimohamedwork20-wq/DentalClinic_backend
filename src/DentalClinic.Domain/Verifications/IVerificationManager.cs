using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DentalClinic.Verifications
{
    public interface IVerificationManager
    {
        Task<string> GenerateAsync(Guid? patientId,Guid? userId,VerificationTypeEnum type);

        Task<Verification> ValidateAsync(string code,VerificationTypeEnum type,Guid? patientId,Guid? userId);

        Task ConsumeAsync(Verification verification);
    }
}
