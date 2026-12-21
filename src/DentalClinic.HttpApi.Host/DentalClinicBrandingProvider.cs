using Microsoft.Extensions.Localization;
using DentalClinic.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace DentalClinic;

[Dependency(ReplaceServices = true)]
public class DentalClinicBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<DentalClinicResource> _localizer;

    public DentalClinicBrandingProvider(IStringLocalizer<DentalClinicResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];

    public override string? LogoUrl => "~/images/logo/leptonxlite/logo-light-thumbnail.png";

    public override string? LogoIconUrl => "~/images/logo/leptonxlite/logo-dark-thumbnail.png";
}
