using AutoMapper;
using DentalClinic.Specialties;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Mapping
{
    public class SpecialtyMappingProfile : Profile
    {
        public SpecialtyMappingProfile()
        {
            CreateMap<Specialty, SpecialtyDto>();
            CreateMap<CreateUpdateSpecialtyDto, Specialty>();
        }
    }
}
