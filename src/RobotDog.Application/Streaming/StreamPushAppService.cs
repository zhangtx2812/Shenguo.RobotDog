using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using RobotDog.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace RobotDog.Streaming;

[Authorize(RobotDogPermissions.StreamPush.Default)]
public class StreamPushAppService : ApplicationService, IStreamPushAppService
{
    private readonly StreamPushManager _streamPushManager;

    public StreamPushAppService(StreamPushManager streamPushManager)
    {
        _streamPushManager = streamPushManager;
    }

    public Task<StreamPushStatusDto> GetStatusAsync()
    {
        return Task.FromResult(_streamPushManager.GetStatus());
    }

    [Authorize(RobotDogPermissions.StreamPush.Start)]
    public Task<StreamPushStatusDto> StartAsync(StartStreamPushInput input)
    {
        if (string.IsNullOrWhiteSpace(input.CloudIp) || input.CloudIp == "YOUR_SERVER_IP")
        {
            throw new BusinessException("RobotDog:CloudIpRequired");
        }

        if (string.IsNullOrWhiteSpace(input.RtspUrl))
        {
            throw new BusinessException("RobotDog:RtspUrlRequired");
        }

        _streamPushManager.Start(
            input.CloudIp.Trim(),
            string.IsNullOrWhiteSpace(input.RtmpPort) ? "1935" : input.RtmpPort.Trim(),
            string.IsNullOrWhiteSpace(input.StreamKey) ? "robotdog" : input.StreamKey.Trim(),
            input.RtspUrl.Trim());

        return Task.FromResult(_streamPushManager.GetStatus());
    }

    [Authorize(RobotDogPermissions.StreamPush.Stop)]
    public Task StopAsync()
    {
        _streamPushManager.Stop();
        return Task.CompletedTask;
    }
}
