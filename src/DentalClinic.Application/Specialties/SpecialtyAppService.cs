using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace DentalClinic.Specialties
{
    public class SpecialtyAppService : CrudAppService<Specialty, SpecialtyDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateSpecialtyDto>, ISpecialtyAppService
    {
        public SpecialtyAppService(IRepository<Specialty, Guid> repository) : base(repository)
        {
            
        }
    }
}
