using System.Threading.Tasks;

namespace DentalClinic.Data;

public interface IDentalClinicDbSchemaMigrator
{
    Task MigrateAsync();
}
