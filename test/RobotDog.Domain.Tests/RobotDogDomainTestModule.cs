using Volo.Abp.Modularity;

namespace RobotDog;

[DependsOn(
    typeof(RobotDogDomainModule),
    typeof(RobotDogTestBaseModule)
)]
public class RobotDogDomainTestModule : AbpModule
{

}
