using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace RobotDog.Devices;

public class RobotDeviceDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<RobotDevice, Guid> _repository;
    private readonly IGuidGenerator _guidGenerator;

    public RobotDeviceDataSeedContributor(
        IRepository<RobotDevice, Guid> repository,
        IGuidGenerator guidGenerator)
    {
        _repository = repository;
        _guidGenerator = guidGenerator;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _repository.GetCountAsync() > 0)
        {
            return;
        }

        await _repository.InsertAsync(new RobotDevice(
            _guidGenerator.Create(),
            "ZSL-1",
            "行者机器人",
            "WiFi: XG01-XXXXXX  |  密码: 12345678  |  IP: 192.168.1.1",
            "rtsp://192.168.1.1:8554/test",
            isBuiltIn: true), autoSave: true);

        await _repository.InsertAsync(new RobotDevice(
            _guidGenerator.Create(),
            "钢镚 L1",
            "智身科技 GENISOM AI",
            "WiFi: XG01-XXXXXX  |  密码: 12345678  |  IP: 192.168.144.144",
            "rtsp://192.168.144.144:8554/test",
            isBuiltIn: true), autoSave: true);
    }
}
