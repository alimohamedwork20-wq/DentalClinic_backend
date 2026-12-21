using Volo.Abp.Modularity;

namespace DentalClinic;

[DependsOn(
    typeof(DentalClinicDomainModule),
    typeof(DentalClinicTestBaseModule)
)]
public class DentalClinicDomainTestModule : AbpModule
{

}
