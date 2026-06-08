using Riok.Mapperly.Abstractions;
using RobotDog.Devices;
using Volo.Abp.Mapperly;

namespace RobotDog;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class RobotDogDeviceMappers : MapperBase<RobotDevice, RobotDeviceDto>
{
    public override partial RobotDeviceDto Map(RobotDevice source);
    public override partial void Map(RobotDevice source, RobotDeviceDto destination);
}
