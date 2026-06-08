using LibVLCSharp.Shared;
using RobotDogViewer.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace RobotDogViewer;

public partial class MainWindow : Window
{
    // ── LibVLC 视频播放 ─────────────────────────────────────
    private LibVLC?       _libVLC;
    private LibVLCSharp.Shared.MediaPlayer? _mediaPlayer;

    // ── FFmpeg 推流进程 ─────────────────────────────────────
    private Process? _pushProcess;
    private bool     _isPushing;

    // ── 设备列表 ────────────────────────────────────────────
    private readonly ObservableCollection<DeviceProfile> _devices = [];

    // ── 时钟 ────────────────────────────────────────────────
    private readonly DispatcherTimer _clockTimer = new();

    // ── 设置文件路径 ────────────────────────────────────────
    private static readonly string SettingsPath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    // ═══════════════════════════════════════════════════════
    //  构造 & 初始化
    // ═══════════════════════════════════════════════════════
    public MainWindow()
    {
        InitializeComponent();

        // 初始化 LibVLC（必须先于 VideoView 绑定）
        Core.Initialize();
        _libVLC     = new LibVLC(enableDebugLogs: false,
                                  "--no-video-title-show",
                                  "--rtsp-tcp",
                                  "--network-caching=500");
        _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVLC);

        // 绑定播放器事件（VLC 回调在非 UI 线程，需 Dispatcher.Invoke）
        _mediaPlayer.Playing          += (_, _) => Dispatcher.Invoke(OnPlaying);
        _mediaPlayer.Stopped          += (_, _) => Dispatcher.Invoke(OnStopped);
        _mediaPlayer.EndReached       += (_, _) => Dispatcher.Invoke(OnStopped);
        _mediaPlayer.EncounteredError += (_, _) => Dispatcher.Invoke(OnError);

        // 时钟
        _clockTimer.Interval = TimeSpan.FromSeconds(1);
        _clockTimer.Tick    += (_, _) => TimeLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        _clockTimer.Start();

        LoadSettings();
    }

    // ── Window Loaded ────────────────────────────────────────
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        RefreshDeviceList();
        SetStatus("就绪", StatusType.Normal);
    }

    // ── VideoView Loaded（必须在此处绑定 MediaPlayer）──────────
    private void VideoView_Loaded(object sender, RoutedEventArgs e)
    {
        if (_mediaPlayer is not null)
            VideoView.MediaPlayer = _mediaPlayer;
    }

    // ═══════════════════════════════════════════════════════
    //  设置加载 & 保存
    // ═══════════════════════════════════════════════════════
    private void LoadSettings()
    {
        // 先加载内置设备
        foreach (var d in DeviceProfile.GetDefaults())
            _devices.Add(d);

        try
        {
            if (File.Exists(SettingsPath))
            {
                var json   = File.ReadAllText(SettingsPath);
                var saved  = JsonSerializer.Deserialize<SavedSettings>(json);

                if (saved?.CloudIp is { } ip)   CloudIpBox.Text   = ip;
                if (saved?.StreamKey is { } key) StreamKeyBox.Text = key;

                if (saved?.CustomDevices is { } customs)
                    foreach (var d in customs)
                        _devices.Add(d);
            }
        }
        catch { /* 首次运行时文件不存在，忽略 */ }
    }

    private void SaveSettings()
    {
        try
        {
            var settings = new SavedSettings
            {
                CloudIp       = CloudIpBox.Text.Trim(),
                StreamKey     = StreamKeyBox.Text.Trim(),
                CustomDevices = _devices.Where(d => !d.IsBuiltIn).ToList(),
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, options));
        }
        catch { /* 保存失败不影响运行 */ }
    }

    // ═══════════════════════════════════════════════════════
    //  设备下拉框
    // ═══════════════════════════════════════════════════════
    private void RefreshDeviceList()
    {
        DeviceComboBox.ItemsSource   = null;
        DeviceListBox.ItemsSource    = null;
        DeviceComboBox.ItemsSource   = _devices;
        DeviceListBox.ItemsSource    = _devices;
        DeviceComboBox.DisplayMemberPath = "Name";

        if (_devices.Count > 0)
        {
            DeviceComboBox.SelectedIndex = 0;
            DeviceListBox.SelectedIndex  = 0;
        }
    }

    private void DeviceComboBox_SelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (DeviceComboBox.SelectedItem is DeviceProfile d)
        {
            RtspUrlBox.Text  = d.RtspUrl;
            PushRtspBox.Text = d.RtspUrl;
            UpdateViewUrl();
            SetStatus($"已选择 {d.Name}", StatusType.Normal);
        }
    }

    // ═══════════════════════════════════════════════════════
    //  视频监控 — 连接 / 断开 / 全屏 / 截图
    // ═══════════════════════════════════════════════════════
    private void ConnectBtn_Click(object sender, RoutedEventArgs e)
    {
        var rtsp = RtspUrlBox.Text.Trim();
        if (string.IsNullOrEmpty(rtsp))
        {
            SetStatus("请输入 RTSP 地址", StatusType.Error);
            return;
        }

        try
        {
            var media = new Media(_libVLC!, new Uri(rtsp));
            _mediaPlayer!.Play(media);

            SetStatus("连接中…", StatusType.Connecting);
            ConnectBtn.IsEnabled    = false;
            DisconnectBtn.IsEnabled = true;
            OverlayMessage.Text     = "正在连接，请稍候…";
        }
        catch (Exception ex)
        {
            SetStatus($"连接失败：{ex.Message}", StatusType.Error);
        }
    }

    private void DisconnectBtn_Click(object sender, RoutedEventArgs e)
        => _mediaPlayer?.Stop();

    private void FullscreenBtn_Click(object sender, RoutedEventArgs e)
    {
        if (WindowStyle == WindowStyle.None)
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowStyle = WindowStyle.None;
            WindowState = WindowState.Maximized;
        }
    }

    private void ScreenshotBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_mediaPlayer is null || !_mediaPlayer.IsPlaying)
        {
            SetStatus("请先连接视频流", StatusType.Error);
            return;
        }

        var dir  = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        var file = $"robotdog_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        var path = Path.Combine(dir, file);

        if (_mediaPlayer.TakeSnapshot(0, path, 0, 0))
        {
            SetStatus($"截图已保存：{path}", StatusType.Normal);
            AppendLog($"📷 截图保存至：{path}");
        }
    }

    // ═══════════════════════════════════════════════════════
    //  MediaPlayer 回调（已在 UI 线程）
    // ═══════════════════════════════════════════════════════
    private void OnPlaying()
    {
        SetStatus("直播中", StatusType.Live);
        OfflineOverlay.Visibility = Visibility.Collapsed;
        ConnectBtn.IsEnabled    = false;
        DisconnectBtn.IsEnabled = true;

        // 获取分辨率
        uint w = 0, h = 0;
        _mediaPlayer?.Size(0, ref w, ref h);
        if (w > 0 && h > 0)
            ResLabel.Text = $"分辨率：{w}×{h}";
    }

    private void OnStopped()
    {
        SetStatus("已断开", StatusType.Normal);
        OfflineOverlay.Visibility = Visibility.Visible;
        OverlayMessage.Text       = "视频已断开，可重新连接";
        ConnectBtn.IsEnabled    = true;
        DisconnectBtn.IsEnabled = false;
        ResLabel.Text = "分辨率：--";
        FpsLabel.Text = "帧率：--";
    }

    private void OnError()
    {
        SetStatus("连接出错", StatusType.Error);
        OfflineOverlay.Visibility = Visibility.Visible;
        OverlayMessage.Text       = "连接失败，请检查 RTSP 地址和 WiFi 连接";
        ConnectBtn.IsEnabled    = true;
        DisconnectBtn.IsEnabled = false;
    }

    // ═══════════════════════════════════════════════════════
    //  远程推流 — 启动 / 停止 FFmpeg 进程
    // ═══════════════════════════════════════════════════════
    private void StartPushBtn_Click(object sender, RoutedEventArgs e)
    {
        var cloudIp  = CloudIpBox.Text.Trim();
        var port     = RtmpPortBox.Text.Trim().Trim();
        var key      = StreamKeyBox.Text.Trim();
        var rtsp     = PushRtspBox.Text.Trim();

        if (string.IsNullOrEmpty(cloudIp) || cloudIp == "YOUR_SERVER_IP")
        {
            AppendLog("⚠ 请先填写云服务器 IP 地址");
            return;
        }
        if (string.IsNullOrEmpty(rtsp))
        {
            AppendLog("⚠ 请填写推流源 RTSP 地址");
            return;
        }

        StopPushInternal();

        var rtmpUrl = $"rtmp://{cloudIp}:{port}/live/{key}";
        // FFmpeg 参数：TCP 传输、直接复制 H264、无音频、低延迟
        var args    = $"-loglevel warning -rtsp_transport tcp -i \"{rtsp}\" "
                    + $"-c:v copy -an -f flv \"{rtmpUrl}\"";

        AppendLog($"▶ 启动推流");
        AppendLog($"  源   ：{rtsp}");
        AppendLog($"  目标 ：{rtmpUrl}");

        try
        {
            _pushProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName               = "ffmpeg",
                    Arguments              = args,
                    UseShellExecute        = false,
                    RedirectStandardError  = true,
                    CreateNoWindow         = true,
                },
                EnableRaisingEvents = true,
            };

            _pushProcess.ErrorDataReceived += (_, ev) =>
            {
                if (ev.Data is { } line)
                    Dispatcher.Invoke(() => AppendLog(line));
            };

            _pushProcess.Exited += (_, _) =>
                Dispatcher.Invoke(() =>
                {
                    if (_isPushing) AppendLog("⚠ FFmpeg 进程意外退出");
                    UpdatePushUi(false);
                });

            _pushProcess.Start();
            _pushProcess.BeginErrorReadLine();
            _isPushing = true;
            UpdatePushUi(true);
            UpdateViewUrl();
            SaveSettings();
        }
        catch (Exception ex)
        {
            AppendLog($"✗ 启动失败（请确认已安装 FFmpeg 并添加到 PATH）：{ex.Message}");
        }
    }

    private void StopPushBtn_Click(object sender, RoutedEventArgs e)
        => StopPushInternal();

    private void StopPushInternal()
    {
        _isPushing = false;
        if (_pushProcess is { HasExited: false })
        {
            try { _pushProcess.Kill(entireProcessTree: true); }
            catch { _pushProcess.Kill(); }
            AppendLog("■ 推流已停止");
        }
        _pushProcess = null;
        UpdatePushUi(false);
    }

    private void UpdatePushUi(bool pushing)
    {
        StartPushBtn.IsEnabled = !pushing;
        StopPushBtn.IsEnabled  = pushing;

        if (pushing)
        {
            PushDot.Fill          = new SolidColorBrush(Color.FromRgb(63, 185, 80));
            PushStatusLabel.Text  = "推流中";
            PushStatusLabel.Foreground = new SolidColorBrush(Color.FromRgb(63, 185, 80));
        }
        else
        {
            PushDot.Fill          = new SolidColorBrush(Color.FromRgb(110, 118, 129));
            PushStatusLabel.Text  = "未推流";
            PushStatusLabel.Foreground = new SolidColorBrush(Color.FromRgb(110, 118, 129));
        }
    }

    private void AppendLog(string msg)
    {
        LogBox.Text += $"[{DateTime.Now:HH:mm:ss}] {msg}\n";
        LogScroll.ScrollToEnd();
    }

    private void ClearLogBtn_Click(object sender, RoutedEventArgs e)
        => LogBox.Text = "";

    private void UpdateViewUrl()
    {
        var ip  = CloudIpBox.Text.Trim();
        ViewUrlLabel.Text = $"http://{ip}:5000";
    }

    private void ViewUrl_Click(object sender, MouseButtonEventArgs e)
    {
        var url = ViewUrlLabel.Text;
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { }
    }

    // ═══════════════════════════════════════════════════════
    //  设备管理
    // ═══════════════════════════════════════════════════════
    private void DeviceListBox_SelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (DeviceListBox.SelectedItem is DeviceProfile d)
        {
            EditNameBox.Text  = d.Name;
            EditBrandBox.Text = d.Brand;
            EditRtspBox.Text  = d.RtspUrl;
            EditWifiBox.Text  = d.WifiInfo;
        }
    }

    private void AddDeviceBtn_Click(object sender, RoutedEventArgs e)
    {
        var d = new DeviceProfile
        {
            Name     = "新设备",
            Brand    = "",
            RtspUrl  = "rtsp://192.168.x.x:8554/test",
            WifiInfo = "",
            IsBuiltIn = false,
        };
        _devices.Add(d);
        DeviceListBox.SelectedItem  = d;
        DeviceComboBox.SelectedItem = d;
        EditNameBox.Focus();
    }

    private void DeleteDeviceBtn_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceListBox.SelectedItem is DeviceProfile d)
        {
            if (d.IsBuiltIn)
            {
                SetStatus("内置设备不可删除", StatusType.Error);
                return;
            }
            _devices.Remove(d);
            SaveSettings();
            SetStatus($"设备「{d.Name}」已删除", StatusType.Normal);
        }
    }

    private void SaveDeviceBtn_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceListBox.SelectedItem is DeviceProfile d)
        {
            d.Name     = EditNameBox.Text.Trim();
            d.Brand    = EditBrandBox.Text.Trim();
            d.RtspUrl  = EditRtspBox.Text.Trim();
            d.WifiInfo = EditWifiBox.Text.Trim();

            // 强制刷新 ComboBox / ListBox 显示
            var idx = _devices.IndexOf(d);
            _devices.RemoveAt(idx);
            _devices.Insert(idx, d);
            DeviceListBox.SelectedIndex  = idx;
            DeviceComboBox.SelectedIndex = idx;

            SaveSettings();
            SetStatus($"设备「{d.Name}」已保存", StatusType.Normal);
        }
    }

    // ═══════════════════════════════════════════════════════
    //  状态指示
    // ═══════════════════════════════════════════════════════
    private enum StatusType { Normal, Connecting, Live, Error }

    private void SetStatus(string text, StatusType type)
    {
        StatusLabel.Text    = text;
        StatusBarText.Text  = text;

        var (dot, border, label) = type switch
        {
            StatusType.Live       => ("#3FB950", "#3FB950", "#3FB950"),
            StatusType.Connecting => ("#D29922", "#D29922", "#D29922"),
            StatusType.Error      => ("#F85149", "#F85149", "#F85149"),
            _                     => ("#6E7681", "#30363D", "#8B949E"),
        };

        static SolidColorBrush B(string hex)
            => new((Color)ColorConverter.ConvertFromString(hex)!);

        StatusDot.Fill           = B(dot);
        StatusBorder.BorderBrush = B(border);
        StatusLabel.Foreground   = B(label);
    }

    // ═══════════════════════════════════════════════════════
    //  清理
    // ═══════════════════════════════════════════════════════
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        _clockTimer.Stop();
        StopPushInternal();

        _mediaPlayer?.Stop();
        _mediaPlayer?.Dispose();
        _libVLC?.Dispose();

        SaveSettings();
    }
}
