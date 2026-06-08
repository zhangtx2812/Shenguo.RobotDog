using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RobotDog.Streaming;

public class StartStreamPushInput
{
    [Required]
    public string CloudIp { get; set; } = "";

    public string RtmpPort { get; set; } = "1935";

    public string StreamKey { get; set; } = "robotdog";

    [Required]
    public string RtspUrl { get; set; } = "";
}

public class StreamPushStatusDto
{
    public bool IsPushing { get; set; }
    public string? RtspUrl { get; set; }
    public string? RtmpUrl { get; set; }
    public string? ViewUrl { get; set; }
    public List<string> Logs { get; set; } = [];
}
