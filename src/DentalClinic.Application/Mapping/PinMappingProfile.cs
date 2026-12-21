using AutoMapper;
using DentalClinic.Pins;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Mapping
{
    public class PinMappingProfile : Profile
    {
        public PinMappingProfile()
        {
            CreateMap<Pin, PinDto>();
            CreateMap<CreateUpdatePinDto, Pin>();
        }
    }
}
