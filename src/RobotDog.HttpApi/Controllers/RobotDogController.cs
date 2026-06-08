using RobotDog.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace RobotDog.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class RobotDogController : AbpControllerBase
{
    protected RobotDogController()
    {
        LocalizationResource = typeof(RobotDogResource);
    }
}
