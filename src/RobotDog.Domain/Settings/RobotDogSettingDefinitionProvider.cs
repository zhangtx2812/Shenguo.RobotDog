using Volo.Abp.Settings;

namespace RobotDog.Settings;

public class RobotDogSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(RobotDogSettings.MySetting1));
    }
}
