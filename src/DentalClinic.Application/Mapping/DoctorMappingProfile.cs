using AutoMapper;
using DentalClinic.Doctors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Mapping
{
    public class DoctorMappingProfile : Profile
    {
        public DoctorMappingProfile()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.SpecialtyTitle, opt => opt.MapFrom(src => src.Specialty.Title))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.User.PhoneNumber));
        }
    }
}
