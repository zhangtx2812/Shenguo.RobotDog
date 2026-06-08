using System;
using Volo.Abp.Application.Services;

namespace RobotDog.Devices;

public interface IRobotDeviceAppService :
    ICrudAppService<RobotDeviceDto, Guid, GetRobotDeviceListInput, CreateUpdateRobotDeviceDto>
{
}
