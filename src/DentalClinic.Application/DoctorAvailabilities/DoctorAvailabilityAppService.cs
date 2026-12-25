using DentalClinic.Doctors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace DentalClinic.DoctorAvailabilities
{
    public class DoctorAvailabilityAppService : ApplicationService, IDoctorAvailabilityAppService
    {
        private IRepository<DoctorAvailability, Guid> _repositories;
        public DoctorAvailabilityAppService(IRepository<DoctorAvailability, Guid> repositories)
        {
            _repositories = repositories;
        }
        public async Task<DoctorAvailabilityDto> CreateAsync(CreateUpdateDoctorAvailabilityDto input)
        {
            if (input.FromTime >= input.ToTime)
            {
                throw new BusinessException("FromTime must be before ToTime.");
            }

            var exists = await _repositories.AnyAsync(x => x.DoctorId == input.DoctorId &&
                                                      x.Day == input.Day);

            if (exists) throw new BusinessException("The doctor already has an appointment scheduled for that day.");

            var doctorAvailability = new DoctorAvailability(input.DoctorId,input.FromTime,input.ToTime,input.Day);

            var inserted = await _repositories.InsertAsync(doctorAvailability);
            return ObjectMapper.Map<DoctorAvailability, DoctorAvailabilityDto>(inserted);
        }
        public async Task<DoctorAvailabilityDto> UpdateAsync(Guid id, CreateUpdateDoctorAvailabilityDto input)
        {
            var doctorAvailability = await _repositories.GetAsync(id);

            var exists = await _repositories.AnyAsync(x => x.Id != id &&
                                          x.DoctorId == input.DoctorId &&
                                          x.Day == input.Day &&
                                          x.FromTime < input.ToTime &&
                                          x.ToTime > input.FromTime);
            ObjectMapper.Map(input, doctorAvailability);

            if(exists) throw new BusinessException("The doctor already has an appointment scheduled for that day.");
            var updated = await _repositories.UpdateAsync(doctorAvailability, autoSave: true);
            return ObjectMapper.Map<DoctorAvailability, DoctorAvailabilityDto>(updated);
        }
        public async Task DeleteAsync(Guid id)
        {
            var doctorAvailability = await _repositories.GetAsync(id);
            await _repositories.DeleteAsync(doctorAvailability);
        }
        public async Task<DoctorAvailabilityDto> GetAsync(Guid id)
        {
            var doctorAvailability = await _repositories.GetAsync(id);

            return ObjectMapper.Map<DoctorAvailability, DoctorAvailabilityDto>(doctorAvailability);
        }
        public async Task<PagedResultDto<DoctorAvailabilityDto>> GetListAsync(GetListInputDto input)
        {
            var query = await _repositories.GetQueryableAsync();
            var queryWithFilter = query.WhereIf(input.DoctorId != Guid.Empty, x => x.DoctorId == input.DoctorId)
                                       .WhereIf(input.Day != null , x => x.Day == input.Day);
            var count = await AsyncExecuter.CountAsync(queryWithFilter);

            var queryWithPaged = await AsyncExecuter.ToListAsync(queryWithFilter
                                                                .OrderBy(x => x.Day)
                                                                .ThenBy(x => x.FromTime)
                                                                .Skip(input.SkipCount)
                                                                .Take(input.MaxResultCount));

            var queryMapping = ObjectMapper.Map<List<DoctorAvailability>, List<DoctorAvailabilityDto>>(queryWithPaged);

            return new PagedResultDto<DoctorAvailabilityDto>(count, queryMapping);
        }
    }
}
