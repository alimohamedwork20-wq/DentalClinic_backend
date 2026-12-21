using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace DentalClinic.Pins
{
    public class PinDto : FullAuditedEntityDto<Guid>
    {
        public string PinCode { get; set; }
        public string PatientId { get; set; }
        public bool IsUsed { get; set; }


    }
}
