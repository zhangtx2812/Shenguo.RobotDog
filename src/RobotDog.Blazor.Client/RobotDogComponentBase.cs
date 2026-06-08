using RobotDog.Localization;
using Volo.Abp.AspNetCore.Components;

namespace RobotDog.Blazor.Client;

public abstract class RobotDogComponentBase : AbpComponentBase
{
    protected RobotDogComponentBase()
    {
        LocalizationResource = typeof(RobotDogResource);
    }
}
