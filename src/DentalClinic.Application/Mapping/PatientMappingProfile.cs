using AutoMapper;
using DentalClinic.Patients;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Mapping
{
    public class PatientMappingProfile : Profile
    {
        public PatientMappingProfile()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreateUpdatePatientDto, Patient>();
        }
    }
}
