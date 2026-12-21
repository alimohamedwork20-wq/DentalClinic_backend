using DentalClinic.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace DentalClinic.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DentalClinicEntityFrameworkCoreModule),
    typeof(DentalClinicApplicationContractsModule)
)]
public class DentalClinicDbMigratorModule : AbpModule
{
}
