using Volo.Abp.Settings;

namespace Lesekumpel.Settings;

public class LesekumpelSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(LesekumpelSettings.MySetting1));
    }
}
