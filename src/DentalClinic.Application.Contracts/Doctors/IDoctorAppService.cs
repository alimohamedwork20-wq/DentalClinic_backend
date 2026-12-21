using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DentalClinic.Doctors
{
    public interface IDoctorAppService : IApplicationService
    {
        Task<DoctorDto> CreateAsync(CreateUpdateDoctorDto input);
        Task<DoctorDto> UpdateAsync(Guid id, CreateUpdateDoctorDto input);
        Task<bool> DeleteAsync(Guid id);
        Task<DoctorDto> GetAsync(Guid id);
        Task<PagedResultDto<DoctorDto>> GetListAsync(GetDoctorsInputDto input);
        Task<ResetPasswordTokenDto> GenerateResetTokenAsync(Guid userId);
    }
}
