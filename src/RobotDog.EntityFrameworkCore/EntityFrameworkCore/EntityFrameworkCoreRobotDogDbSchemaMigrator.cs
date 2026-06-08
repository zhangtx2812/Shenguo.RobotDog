using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RobotDog.Data;
using Volo.Abp.DependencyInjection;

namespace RobotDog.EntityFrameworkCore;

public class EntityFrameworkCoreRobotDogDbSchemaMigrator
    : IRobotDogDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreRobotDogDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the RobotDogDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<RobotDogDbContext>()
            .Database
            .MigrateAsync();
    }
}
