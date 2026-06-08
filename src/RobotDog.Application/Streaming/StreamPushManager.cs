using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Volo.Abp.DependencyInjection;

namespace RobotDog.Streaming;

public class StreamPushManager : ISingletonDependency
{
    private readonly object _lock = new();
    private Process? _process;
    private bool _isPushing;
    private string? _rtspUrl;
    private string? _rtmpUrl;
    private string? _viewUrl;
    private readonly ConcurrentQueue<string> _logs = new();

    public StreamPushStatusDto GetStatus()
    {
        lock (_lock)
        {
            return new StreamPushStatusDto
            {
                IsPushing = _isPushing && _process is { HasExited: false },
                RtspUrl = _rtspUrl,
                RtmpUrl = _rtmpUrl,
                ViewUrl = _viewUrl,
                Logs = _logs.ToList()
            };
        }
    }

    public void Start(string cloudIp, string rtmpPort, string streamKey, string rtspUrl)
    {
        lock (_lock)
        {
            StopInternal(logStop: false);

            var rtmpUrl = $"rtmp://{cloudIp}:{rtmpPort}/live/{streamKey}";
            var args = $"-loglevel warning -rtsp_transport tcp -i \"{rtspUrl}\" "
                     + $"-c:v copy -an -f flv \"{rtmpUrl}\"";

            AppendLog("▶ 启动推流");
            AppendLog($"  源   ：{rtspUrl}");
            AppendLog($"  目标 ：{rtmpUrl}");

            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                },
                EnableRaisingEvents = true,
            };

            _process.ErrorDataReceived += (_, ev) =>
            {
                if (!string.IsNullOrWhiteSpace(ev.Data))
                {
                    AppendLog(ev.Data!);
                }
            };

            _process.Exited += (_, _) =>
            {
                lock (_lock)
                {
                    if (_isPushing)
                    {
                        AppendLog("⚠ FFmpeg 进程意外退出");
                    }
                    _isPushing = false;
                }
            };

            try
            {
                _process.Start();
                _process.BeginErrorReadLine();
                _isPushing = true;
                _rtspUrl = rtspUrl;
                _rtmpUrl = rtmpUrl;
                _viewUrl = $"http://{cloudIp}:5000";
            }
            catch (Exception ex)
            {
                AppendLog($"✗ 启动失败（请确认已安装 FFmpeg 并添加到 PATH）：{ex.Message}");
                StopInternal(logStop: false);
                throw;
            }
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            StopInternal(logStop: true);
        }
    }

    private void StopInternal(bool logStop)
    {
        _isPushing = false;

        if (_process is { HasExited: false })
        {
            try
            {
                _process.Kill(entireProcessTree: true);
            }
            catch
            {
                try { _process.Kill(); } catch { /* ignore */ }
            }

            if (logStop)
            {
                AppendLog("■ 推流已停止");
            }
        }

        _process?.Dispose();
        _process = null;
    }

    private void AppendLog(string message)
    {
        _logs.Enqueue($"[{DateTime.Now:HH:mm:ss}] {message}");

        while (_logs.Count > 200 && _logs.TryDequeue(out _))
        {
        }
    }
}
