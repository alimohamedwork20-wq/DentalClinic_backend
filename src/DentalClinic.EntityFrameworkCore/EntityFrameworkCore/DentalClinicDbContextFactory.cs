using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DentalClinic.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class DentalClinicDbContextFactory : IDesignTimeDbContextFactory<DentalClinicDbContext>
{
    public DentalClinicDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        DentalClinicEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<DentalClinicDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new DentalClinicDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../DentalClinic.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
