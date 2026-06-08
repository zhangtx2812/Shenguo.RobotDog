using RobotDog.Localization;
using Volo.Abp.Application.Services;

namespace RobotDog;

/* Inherit your application services from this class.
 */
public abstract class RobotDogAppService : ApplicationService
{
    protected RobotDogAppService()
    {
        LocalizationResource = typeof(RobotDogResource);
    }
}
