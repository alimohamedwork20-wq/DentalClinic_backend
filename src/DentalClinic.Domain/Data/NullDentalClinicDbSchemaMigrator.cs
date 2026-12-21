using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DentalClinic.Data;

/* This is used if database provider does't define
 * IDentalClinicDbSchemaMigrator implementation.
 */
public class NullDentalClinicDbSchemaMigrator : IDentalClinicDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
