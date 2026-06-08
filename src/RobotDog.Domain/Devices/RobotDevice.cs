using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace RobotDog.Devices;

public class RobotDevice : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string WifiInfo { get; set; } = "";
    public string RtspUrl { get; set; } = "";
    public bool IsBuiltIn { get; set; }

    protected RobotDevice()
    {
    }

    public RobotDevice(
        Guid id,
        string name,
        string brand,
        string wifiInfo,
        string rtspUrl,
        bool isBuiltIn = false)
        : base(id)
    {
        Name = name;
        Brand = brand;
        WifiInfo = wifiInfo;
        RtspUrl = rtspUrl;
        IsBuiltIn = isBuiltIn;
    }
}
