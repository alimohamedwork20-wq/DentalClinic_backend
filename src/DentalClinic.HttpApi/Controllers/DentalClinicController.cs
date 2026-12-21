using DentalClinic.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace DentalClinic.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class DentalClinicController : AbpControllerBase
{
    protected DentalClinicController()
    {
        LocalizationResource = typeof(DentalClinicResource);
    }
}
