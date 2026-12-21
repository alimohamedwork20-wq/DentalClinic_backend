using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DentalClinic.Patients
{
    public interface IPatientsAppService : IApplicationService
    {
        Task<PatientDto> GetAsync(Guid id);
        Task<PagedResultDto<PatientDto>> GetListAsync(GetPatientsInputDto input);
        Task<PatientCreationResultDto> CreateAsync(CreateUpdatePatientDto input);
        Task<PatientDto> UpdateAsync(Guid id, CreateUpdatePatientDto input);
        Task DeleteAsync(Guid id);
        Task<PatientDto> CreatePatientAndUserForRegister(CreatePatientAndUserForRegisterDto input);
        Task<PatientDto> AlreadyHavePatient(Guid patientId, CreatePatientUserDto input, string verificationCode);
    }
}
