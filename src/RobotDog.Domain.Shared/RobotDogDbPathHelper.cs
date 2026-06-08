using System;
using System.IO;

namespace RobotDog;

public static class RobotDogDbPathHelper
{
    public static string GetDatabasePath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "RobotDog.slnx")))
            {
                return Path.Combine(directory.FullName, "RobotDog.db");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "RobotDog.db");
    }
}
