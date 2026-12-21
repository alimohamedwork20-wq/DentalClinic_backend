using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DentalClinic.Pins
{
    public interface IPinAppService : ICrudAppService<PinDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePinDto>
    {
        Task<object> RegisterFromPin(Guid patientId, string PatientPhone);
    }
}
