using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;

namespace DentalClinic.Specialties
{
    public class Specialty : FullAuditedEntity<Guid>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public TimeSpan Duration { get; set; } = TimeSpan.Zero;

        public Specialty(string Title, string Description, decimal Price, TimeSpan Duration)
        {
            this.Title = Title;
            this.Description = Description;
            this.Price = Price;
            this.Duration = Duration;
        }
    }
}
