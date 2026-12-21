using Volo.Abp.Modularity;

namespace DentalClinic;

[DependsOn(
    typeof(DentalClinicApplicationModule),
    typeof(DentalClinicDomainTestModule)
)]
public class DentalClinicApplicationTestModule : AbpModule
{

}
