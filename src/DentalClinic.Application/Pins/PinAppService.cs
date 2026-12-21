using DentalClinic.Patients;
using DentalClinic.Verifications;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace DentalClinic.Pins
{
    public class PinAppService : CrudAppService<Pin, PinDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePinDto>, IPinAppService
    {
        private readonly IRepository<Pin, Guid> _pinRepository;
        private readonly IRepository<Patient, Guid> _patients;
        private readonly IVerificationManager _verificationManager;
        public PinAppService(IRepository<Pin, Guid> repository, IRepository<Patient, Guid> _patients, IVerificationManager verificationManager) : base(repository)
        {
            _pinRepository = repository;
            this._patients = _patients;
            _verificationManager = verificationManager;
        }
        public override async Task<PinDto> CreateAsync(CreateUpdatePinDto input)
        {
            var patient = await _patients.FindAsync(x => x.Id == input.PatientId);
            if (patient == null)
            {
                throw new EntityNotFoundException("Patient not found");
            }
            var pin = new Pin(input.PatientId);
            await Repository.InsertAsync(pin);
            return ObjectMapper.Map<Pin, PinDto>(pin);
        }

        public async Task<object> RegisterFromPin(Guid pinCodeInput, string PatientPhone)
        {
            var patient = await _patients.FindAsync(x => x.Phone == PatientPhone);
            var pin = await _pinRepository.FindAsync(x => x.PinCode == pinCodeInput.ToString() && !x.IsUsed);
            if (patient == null) throw new EntityNotFoundException("Phone not found");
            if (pin == null) throw new EntityNotFoundException("Pin not found");
            if (pin.IsUsed) throw new BusinessException("Pin is already used");
            if (pin.PatientId != patient.Id) throw new BusinessException("Pin does not belong to the specified patient");
            pin.IsUsed = true;
            await _pinRepository.UpdateAsync(pin, autoSave: true);

            var code = await _verificationManager.GenerateAsync(patient.Id, null, VerificationTypeEnum.PatientRegistration);

            return new { Code = code, PatientId = patient.Id };
        }
    }
}
