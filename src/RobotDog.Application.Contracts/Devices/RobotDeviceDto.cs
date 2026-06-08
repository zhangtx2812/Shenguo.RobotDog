using System;
using Volo.Abp.Application.Dtos;

namespace RobotDog.Devices;

public class RobotDeviceDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string WifiInfo { get; set; } = "";
    public string RtspUrl { get; set; } = "";
    public bool IsBuiltIn { get; set; }
}
