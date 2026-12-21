using Volo.Abp.Modularity;

namespace DentalClinic;

public abstract class DentalClinicApplicationTestBase<TStartupModule> : DentalClinicTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
