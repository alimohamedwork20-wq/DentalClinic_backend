using DentalClinic.DoctorAvailabilities;
using DentalClinic.Doctors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Configurations
{
    public class DoctorAvailabilitiesConfiguration : IEntityTypeConfiguration<DoctorAvailability>
    {
        public void Configure(EntityTypeBuilder<DoctorAvailability> builder)
        {

            builder.ToTable("DoctorAvailabilities");

            builder.HasOne<Doctor>()
             .WithMany()
             .HasForeignKey(x => x.DoctorId);

            builder.HasIndex(x => new { x.DoctorId, x.Day })
             .IsUnique()
             .HasFilter("[IsDeleted] = 0");
        }
    }
}
