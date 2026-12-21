using DentalClinic.Samples;
using Xunit;

namespace DentalClinic.EntityFrameworkCore.Domains;

[Collection(DentalClinicTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<DentalClinicEntityFrameworkCoreTestModule>
{

}
