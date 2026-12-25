using AutoMapper;
using DentalClinic.DoctorAvailabilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Mapping
{
    public class DoctorAvailabilityMappingProfile : Profile
    {
        public DoctorAvailabilityMappingProfile()
        {
            CreateMap<DoctorAvailability, DoctorAvailabilityDto>();
            CreateMap<CreateUpdateDoctorAvailabilityDto, DoctorAvailability>();

        }
    }
}
