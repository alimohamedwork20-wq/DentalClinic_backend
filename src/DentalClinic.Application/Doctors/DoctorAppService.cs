using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;    
namespace DentalClinic.Doctors
{
    public class DoctorAppService : DentalClinicAppService, IDoctorAppService
    {
        private readonly IRepository<Doctor, Guid> _doctorRepository;
        private readonly IdentityUserManager _identityUserManager;
        private readonly IRepository<IdentityUser, Guid> _userRepository;


        public DoctorAppService(IRepository<Doctor, Guid> doctorRepository, IdentityUserManager identityUserManager, IRepository<IdentityUser, Guid> userRepository)
        {
            _doctorRepository = doctorRepository;
            _identityUserManager = identityUserManager;
            _userRepository = userRepository;
        }
        
        public async Task<DoctorDto> CreateAsync(CreateUpdateDoctorDto input)
        {
            var existingUserEmail = await _identityUserManager.FindByEmailAsync(input.Email);
            var existingUserName = await _identityUserManager.FindByNameAsync(input.UserName);
            var existingUserPhone = await _userRepository.AnyAsync(u => u.PhoneNumber == input.PhoneNumber);
            if (existingUserEmail != null) throw new InvalidOperationException("A user with the same username already exists.");
            if (existingUserName != null) throw new InvalidOperationException("A user with the same email already exists.");
            if (existingUserPhone) throw new InvalidOperationException("A user with the same phone number already exists.");
            var user = new IdentityUser(GuidGenerator.Create(), input.UserName, input.Email)
            {
                Name = input.FullName.Trim()
            };
            
            if(input.PhoneNumber != null)
            {
                user.SetPhoneNumber(input.PhoneNumber, false);
            }
            var passwordTwo = $"Doctor{Guid.NewGuid().ToString("N")[..8]}#1aA";
            var password = string.IsNullOrWhiteSpace(input.Password)? passwordTwo: input.Password;

            (await _identityUserManager.CreateAsync(user, password)).CheckErrors();
            (await _identityUserManager.AddToRoleAsync(user, "doctor")).CheckErrors();
            var doctor = new Doctor
            (
                input.FullName.Trim(),
                input.Age,
                input.Gender,
                input.SpecialtyId,
                input.Bio,
                user.Id
            );
            await _doctorRepository.InsertAsync(doctor);
            return ObjectMapper.Map<Doctor, DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var doctor = await _doctorRepository.GetAsync(id);
            var user = await _identityUserManager.GetByIdAsync(doctor.UserId);
            if (doctor == null) throw new EntityNotFoundException(typeof(Doctor), id);
            await _doctorRepository.DeleteAsync(doctor);
            await _identityUserManager.DeleteAsync(user);
            return true;
        }

        public async Task<DoctorDto> GetAsync(Guid id)
        {
            var doctor = await _doctorRepository.GetAsync(id);
            if (doctor == null) throw new EntityNotFoundException(typeof(Doctor), id);
            return ObjectMapper.Map<Doctor, DoctorDto>(doctor);
        }

        public async Task<PagedResultDto<DoctorDto>> GetListAsync(GetDoctorsInputDto input)
        {
            if(input.Sorting.IsNullOrWhiteSpace()) input.Sorting = nameof(Doctor.FullName);

            var query = await _doctorRepository.WithDetailsAsync(s => s.Specialty, u=> u.User);
            var queriWithFilter = query.WhereIf(input.Filter != null, d => d.FullName.Contains(input.Filter))
                                       .WhereIf(input.Gender != null, d => d.Gender == input.Gender)
                                       .WhereIf(input.SpecialtyId != null, d => d.SpecialtyId == input.SpecialtyId);
        
            var totalCount = await AsyncExecuter.CountAsync(queriWithFilter);
            var queryWithPaged = await AsyncExecuter.ToListAsync(queriWithFilter
                                              .OrderBy(input.Sorting ?? nameof(Doctor.FullName))
                                              .Skip(input.SkipCount)
                                              .Take(input.MaxResultCount));

            var doctorsDto = ObjectMapper.Map<List<Doctor>, List<DoctorDto>>(queryWithPaged);
            return new PagedResultDto<DoctorDto>(totalCount, doctorsDto);
        }

        public async Task<DoctorDto> UpdateAsync(Guid id, CreateUpdateDoctorDto input)
        {
            var doctor = await _doctorRepository.GetAsync(id);
            if (doctor == null) throw new EntityNotFoundException(typeof(Doctor), id);
            ObjectMapper.Map(input, doctor);
            var updated = await _doctorRepository.UpdateAsync(doctor, autoSave: true);
            return ObjectMapper.Map<Doctor, DoctorDto>(updated);
        }

        [Authorize(Roles = "admin")]
        public async Task<ResetPasswordTokenDto> GenerateResetTokenAsync(Guid userId)
        {
            var user = await _identityUserManager.GetByIdAsync(userId);

            var token = await _identityUserManager.GeneratePasswordResetTokenAsync(user);

            return new ResetPasswordTokenDto
            {
                UserId = user.Id,
                ResetToken = token
            };
        }
    }
}
