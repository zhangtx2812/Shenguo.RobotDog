using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace RobotDog.Streaming;

public interface IStreamPushAppService : IApplicationService
{
    Task<StreamPushStatusDto> GetStatusAsync();
    Task<StreamPushStatusDto> StartAsync(StartStreamPushInput input);
    Task StopAsync();
}
