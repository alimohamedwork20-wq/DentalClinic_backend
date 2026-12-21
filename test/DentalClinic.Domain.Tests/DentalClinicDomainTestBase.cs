using Volo.Abp.Modularity;

namespace DentalClinic;

/* Inherit from this class for your domain layer tests. */
public abstract class DentalClinicDomainTestBase<TStartupModule> : DentalClinicTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
