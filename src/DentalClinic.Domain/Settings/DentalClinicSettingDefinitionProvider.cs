using Volo.Abp.Settings;

namespace DentalClinic.Settings;

public class DentalClinicSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(DentalClinicSettings.MySetting1));
    }
}
