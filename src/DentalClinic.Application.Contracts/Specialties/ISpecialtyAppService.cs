using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DentalClinic.Specialties
{
    public interface ISpecialtyAppService : ICrudAppService<SpecialtyDto,Guid,PagedAndSortedResultRequestDto,CreateUpdateSpecialtyDto>
    {
    }
}
