using RobotDog.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace RobotDog.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(RobotDogDomainModule),
    typeof(RobotDogEntityFrameworkCoreModule),
    typeof(RobotDogApplicationContractsModule)
)]
public class RobotDogDbMigratorModule : AbpModule
{
}
