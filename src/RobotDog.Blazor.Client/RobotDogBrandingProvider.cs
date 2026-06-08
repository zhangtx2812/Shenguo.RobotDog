using Microsoft.Extensions.Localization;
using RobotDog.Localization;
using Microsoft.Extensions.Localization;
using RobotDog.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace RobotDog.Blazor.Client;

[Dependency(ReplaceServices = true)]
public class RobotDogBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<RobotDogResource> _localizer;

    public RobotDogBrandingProvider(IStringLocalizer<RobotDogResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
