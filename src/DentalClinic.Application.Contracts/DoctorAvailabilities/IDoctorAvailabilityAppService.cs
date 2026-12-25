using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DentalClinic.DoctorAvailabilities
{
    public interface IDoctorAvailabilityAppService : IApplicationService
    {
        Task<DoctorAvailabilityDto> CreateAsync(CreateUpdateDoctorAvailabilityDto input);
        Task<DoctorAvailabilityDto> UpdateAsync(Guid id, CreateUpdateDoctorAvailabilityDto input);
        Task<DoctorAvailabilityDto> GetAsync(Guid id);
        Task<PagedResultDto<DoctorAvailabilityDto>> GetListAsync(GetListInputDto input);
        Task DeleteAsync(Guid id);
    }
}
