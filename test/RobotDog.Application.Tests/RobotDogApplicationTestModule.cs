using Volo.Abp.Modularity;

namespace RobotDog;

[DependsOn(
    typeof(RobotDogApplicationModule),
    typeof(RobotDogDomainTestModule)
)]
public class RobotDogApplicationTestModule : AbpModule
{

}
