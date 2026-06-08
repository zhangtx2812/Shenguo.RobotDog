using Volo.Abp.Modularity;

namespace RobotDog;

public abstract class RobotDogApplicationTestBase<TStartupModule> : RobotDogTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
