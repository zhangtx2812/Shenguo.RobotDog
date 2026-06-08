using Volo.Abp.Modularity;

namespace RobotDog;

/* Inherit from this class for your domain layer tests. */
public abstract class RobotDogDomainTestBase<TStartupModule> : RobotDogTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
