using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace RobotDog.Data;

/* This is used if database provider does't define
 * IRobotDogDbSchemaMigrator implementation.
 */
public class NullRobotDogDbSchemaMigrator : IRobotDogDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
