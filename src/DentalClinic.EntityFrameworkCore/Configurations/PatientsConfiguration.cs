using DentalClinic.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Configurations
{
    public class PatientsConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.FullName).HasMaxLength(120);
            builder.Property(p => p.Phone).HasMaxLength(13);
            builder.Property(p => p.Gender).HasMaxLength(7);
            builder.ToTable("Patients");
        }
    }
}
