using DentalClinic;
using DentalClinic.Verifications;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Guids;
using Volo.Abp.Timing;

public class VerificationManager : DomainService, IVerificationManager
{
    private readonly IRepository<Verification, Guid> _repository;

    public VerificationManager(
        IRepository<Verification, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<string> GenerateAsync(Guid? patientId,Guid? userId,VerificationTypeEnum type)
    {
        CheckOwner(patientId, userId);

        var oldVerifications = await _repository.GetListAsync(
            x => x.PatientId == patientId &&
                 x.UserId == userId &&
                 x.Type == type &&
                 !x.IsUsed
        );

        foreach (var oldVerification in oldVerifications)
        {
            oldVerification.MarkAsUsed();

            await _repository.UpdateAsync(oldVerification);
        }

        var code = RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString();

        var codeHash = ComputeCodeHash(code);

        var verification = new Verification(
            GuidGenerator.Create(),
            patientId,
            userId,
            type,
            codeHash,
            Clock.Now.AddMinutes(10)
        );

        await _repository.InsertAsync(verification);

        return code;
    }

    public async Task<Verification> ValidateAsync(string code, VerificationTypeEnum type, Guid? patientId, Guid? userId)
    {
        CheckOwner(patientId, userId);

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new BusinessException("Verification:InvalidOrExpired");
        }

        var codeHash = ComputeCodeHash(code);

        var verification = await _repository.FirstOrDefaultAsync(
            x => x.PatientId == patientId &&
                 x.UserId == userId &&
                 x.Type == type &&
                 x.CodeHash == codeHash &&
                 !x.IsUsed &&
                 x.ExpirationTime > Clock.Now
        );

        if (verification == null)
        {
            throw new BusinessException("Verification:InvalidOrExpired");
        }

        return verification;
    }

    public async Task ConsumeAsync(Verification verification)
    {
        if (verification == null)
        {
            throw new BusinessException("Verification:NotFound");
        }

        if (verification.IsUsed || verification.ExpirationTime <= Clock.Now)
        {
            throw new BusinessException("Verification:InvalidOrExpired");
        }

        verification.MarkAsUsed();

        await _repository.UpdateAsync(verification);
    }

    private void CheckOwner(Guid? patientId, Guid? userId)
    {
        if (patientId.HasValue == userId.HasValue)
        {
            throw new BusinessException("Verification:InvalidOwner");
        }
    }

    private string ComputeCodeHash(string code)
    {
        var bytes = Encoding.UTF8.GetBytes(code);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}