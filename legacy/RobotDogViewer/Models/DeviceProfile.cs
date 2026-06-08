namespace RobotDogViewer.Models;

/// <summary>机器狗设备配置信息</summary>
public class DeviceProfile
{
    public string Name     { get; set; } = "";
    public string Brand    { get; set; } = "";
    public string WifiInfo { get; set; } = "";
    public string RtspUrl  { get; set; } = "";
    public bool   IsBuiltIn { get; set; } = false;   // 内置设备不可删除

    public override string ToString() => Name;

    /// <summary>返回两款内置设备的默认配置</summary>
    public static List<DeviceProfile> GetDefaults() =>
    [
        new()
        {
            Name      = "ZSL-1",
            Brand     = "行者机器人",
            WifiInfo  = "WiFi: XG01-XXXXXX  |  密码: 12345678  |  IP: 192.168.1.1",
            RtspUrl   = "rtsp://192.168.1.1:8554/test",
            IsBuiltIn = true,
        },
        new()
        {
            Name      = "钢镚 L1",
            Brand     = "智身科技 GENISOM AI",
            WifiInfo  = "WiFi: XG01-XXXXXX  |  密码: 12345678  |  IP: 192.168.144.144",
            RtspUrl   = "rtsp://192.168.144.144:8554/test",
            IsBuiltIn = true,
        },
    ];
}

/// <summary>持久化存储的设置</summary>
public class SavedSettings
{
    public string?             CloudIp       { get; set; }
    public string?             StreamKey     { get; set; }
    public List<DeviceProfile>? CustomDevices { get; set; }
}
