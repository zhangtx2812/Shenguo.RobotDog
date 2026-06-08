using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace RobotDog.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class RobotDogDbContextFactory : IDesignTimeDbContextFactory<RobotDogDbContext>
{
    public RobotDogDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        RobotDogEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<RobotDogDbContext>()
            .UseSqlite(configuration.GetConnectionString("Default"));
        
        return new RobotDogDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../RobotDog.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
