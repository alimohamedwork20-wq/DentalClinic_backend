
using DentalClinic.Pins;
using DentalClinic.Verifications;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace DentalClinic.Patients
{
    public class PatientsAppService : ApplicationService, IPatientsAppService
    {

        #region Props
        private readonly IRepository<Patient, Guid> _repository;
        private readonly IdentityUserManager _userManager;
        private readonly IRepository<IdentityUser, Guid> _userRepository;
        private readonly IRepository<Pin, Guid> _pinRepository;
        private readonly IVerificationManager _verificationManager;
        #endregion

        #region Constructor
        public PatientsAppService(
            IRepository<Patient, Guid> repository,
            IdentityUserManager userManager,
            IRepository<IdentityUser, Guid> userRepository,
            IRepository<Pin, Guid> pinRepository,
            IVerificationManager verificationManager)
        {
            _repository = repository;
            _userManager = userManager;
            _userRepository = userRepository;
            _pinRepository = pinRepository;
            _verificationManager = verificationManager;
        }

        #endregion

        // =========================
        // Queries
        // =========================

        public async Task<PatientDto> GetAsync(Guid id)
        {
            var patient = await _repository.GetAsync(id);

            return ObjectMapper.Map<Patient, PatientDto>(patient);
        }

        public async Task<PagedResultDto<PatientDto>> GetListAsync(GetPatientsInputDto input)
        {
            var query = await _repository.GetQueryableAsync();

            var filteredQuery = query
                .WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                    p => p.FullName.Contains(input.Filter))
                .WhereIf(
                    input.Gender.HasValue,
                    p => p.Gender == input.Gender.Value);

            var totalCount = await AsyncExecuter.CountAsync(filteredQuery);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting)
                ? nameof(Patient.Id)
                : input.Sorting;

            var patients = await AsyncExecuter.ToListAsync(
                filteredQuery
                    .OrderBy(sorting)
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount));

            var patientDtos = ObjectMapper.Map<List<Patient>, List<PatientDto>>(
                patients);

            return new PagedResultDto<PatientDto>(
                totalCount,
                patientDtos);
        }

        // =========================
        // CRUD
        // =========================

        public async Task<PatientCreationResultDto> CreateAsync(CreateUpdatePatientDto input)
        {
            var phoneExists = await _repository.AnyAsync(
                p => p.Phone == input.Phone);

            if (phoneExists)
                throw new BusinessException("Patient:PhoneAlreadyExists");

            var patient = ObjectMapper.Map<CreateUpdatePatientDto, Patient>(
                input);

            var insertedPatient = await _repository.InsertAsync(
                patient,
                autoSave: true);

            var pin = new Pin(insertedPatient.Id);

            await _pinRepository.InsertAsync(pin, autoSave: true);

            return new PatientCreationResultDto
            {
                Patient = ObjectMapper.Map<Patient, PatientDto>(insertedPatient),
                Pin = ObjectMapper.Map<Pin, PinDto>(pin)
            };
        }

        public async Task<PatientDto> UpdateAsync(Guid id,CreateUpdatePatientDto input)
        {
            var patient = await _repository.GetAsync(id);

            var phoneExists = await _repository.AnyAsync(
                p => p.Phone == input.Phone && p.Id != id);

            if (phoneExists)
                throw new BusinessException("Patient:PhoneAlreadyExists");

            ObjectMapper.Map(input, patient);

            var updatedPatient = await _repository.UpdateAsync(
                patient,
                autoSave: true);

            return ObjectMapper.Map<Patient, PatientDto>(updatedPatient);
        }

        public async Task DeleteAsync(Guid id)
        {
            var patient = await _repository.GetAsync(id);

            if (patient.UserId.HasValue && patient.UserId.Value != Guid.Empty)
            {
                var user = await _userRepository.FindAsync(patient.UserId.Value);

                if (user != null)
                {
                    var result = await _userManager.DeleteAsync(user);

                    if (!result.Succeeded)
                    {
                        throw new BusinessException(
                            string.Join(", ", result.Errors.Select(x => x.Description))
                        );
                    }
                }
            }

            await _repository.DeleteAsync(patient, autoSave: true);
        }

        // =========================
        // Registration
        // =========================

        public async Task<PatientDto> CreatePatientAndUserForRegister(CreatePatientAndUserForRegisterDto input)
        {
            var patientPhoneExists = await _repository.AnyAsync(
                p => p.Phone == input.PhoneNumber);

            if (patientPhoneExists)
                throw new BusinessException("Patient:PhoneAlreadyExists");

            await CheckUserUniquenessAsync(
                input.UserName,
                input.Email,
                input.PhoneNumber);

            var user = await CreateUserAsync(
                input.UserName,
                input.Email,
                input.FullName,
                input.PhoneNumber,
                input.Password);

            var patient = new Patient(
                input.FullName.Trim(),
                input.PhoneNumber,
                input.Address,
                input.Gender,
                input.DateOfBirth,
                user.Id);

            await _repository.InsertAsync(patient, autoSave: true);

            return ObjectMapper.Map<Patient, PatientDto>(patient);
        }

        public async Task<PatientDto> AlreadyHavePatient(Guid patientId,CreatePatientUserDto input, string verificationCode)
        {
            var patient = await _repository.GetAsync(patientId);
            var verification = await _verificationManager.ValidateAsync(verificationCode,VerificationTypeEnum.PatientRegistration, patientId,null);
            var pin = await _pinRepository.FirstOrDefaultAsync(p => p.PatientId == patientId);

            if (pin == null) throw new EntityNotFoundException(typeof(Pin), patientId);

            if (pin.IsUsed == false) throw new BusinessException("Patient:PinNotVerified");

            if(patient.UserId.HasValue) throw new BusinessException("Patient:UserAlreadyExists");
            
            await CheckUserUniquenessAsync(
                input.UserName,
                input.Email,
                patient.Phone);

            var user = await CreateUserAsync(
                input.UserName,
                input.Email,
                patient.FullName,
                patient.Phone,
                input.Password);

            patient.UserId = user.Id;

            await _repository.UpdateAsync(patient, autoSave: true);
            await _verificationManager.ConsumeAsync(verification);
            return ObjectMapper.Map<Patient, PatientDto>(patient);
        }

        // =========================
        // Private Helpers
        // =========================

        private async Task CheckUserUniquenessAsync(string userName,string email,string phoneNumber)
        {
            if (await _userManager.FindByNameAsync(userName) != null)
                throw new BusinessException("User:UserNameAlreadyExists");

            if (await _userManager.FindByEmailAsync(email) != null)
                throw new BusinessException("User:EmailAlreadyExists");

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                var phoneExists = await _userRepository.AnyAsync(
                    u => u.PhoneNumber == phoneNumber);

                if (phoneExists)
                    throw new BusinessException("User:PhoneAlreadyExists");
            }
        }

        private async Task<IdentityUser> CreateUserAsync(string userName,string email,string fullName,string phoneNumber,string password)
        {
            var user = new IdentityUser(
                GuidGenerator.Create(),
                userName,
                email)
            {
                Name = fullName.Trim()
            };

            if (!string.IsNullOrWhiteSpace(phoneNumber))
                user.SetPhoneNumber(phoneNumber, false);

            (await _userManager.CreateAsync(user, password)).CheckErrors();

            (await _userManager.AddToRoleAsync(user, "patient")).CheckErrors();

            return user;
        }
    }
}
