using Volo.Abp.Application.Dtos;

namespace RobotDog.Devices;

public class GetRobotDeviceListInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
