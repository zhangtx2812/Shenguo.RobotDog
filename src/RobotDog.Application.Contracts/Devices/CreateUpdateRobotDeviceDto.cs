using System.ComponentModel.DataAnnotations;

namespace RobotDog.Devices;

public class CreateUpdateRobotDeviceDto
{
    [Required]
    [StringLength(128)]
    public string Name { get; set; } = "";

    [StringLength(128)]
    public string Brand { get; set; } = "";

    [StringLength(512)]
    public string WifiInfo { get; set; } = "";

    [Required]
    [StringLength(512)]
    public string RtspUrl { get; set; } = "";
}
