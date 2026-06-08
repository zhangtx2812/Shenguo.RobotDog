using System.Windows;

namespace RobotDogViewer;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // LibVLC 核心库由 MainWindow 初始化时调用
    }
}
