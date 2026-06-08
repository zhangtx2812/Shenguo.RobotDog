using System.Threading.Tasks;

namespace RobotDog.Data;

public interface IRobotDogDbSchemaMigrator
{
    Task MigrateAsync();
}
