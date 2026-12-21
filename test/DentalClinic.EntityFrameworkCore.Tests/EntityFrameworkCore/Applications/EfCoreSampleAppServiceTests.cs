using DentalClinic.Samples;
using Xunit;

namespace DentalClinic.EntityFrameworkCore.Applications;

[Collection(DentalClinicTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<DentalClinicEntityFrameworkCoreTestModule>
{

}
