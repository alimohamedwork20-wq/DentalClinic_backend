using DentalClinic.Localization;
using Volo.Abp.Application.Services;

namespace DentalClinic;

/* Inherit your application services from this class.
 */
public abstract class DentalClinicAppService : ApplicationService
{
    protected DentalClinicAppService()
    {
        LocalizationResource = typeof(DentalClinicResource);
    }
}
