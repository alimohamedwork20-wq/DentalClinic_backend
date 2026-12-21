using Xunit;

namespace DentalClinic.EntityFrameworkCore;

[CollectionDefinition(DentalClinicTestConsts.CollectionDefinitionName)]
public class DentalClinicEntityFrameworkCoreCollection : ICollectionFixture<DentalClinicEntityFrameworkCoreFixture>
{

}
