using Microsoft.Extensions.Hosting;
using Serilog; // 添加 Serilog 引用
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.UI.Models;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace StudentInfoSystem.UI.Services
{
    public class AutoSaveService : IHostedService, IDisposable
    {
        private readonly AppSettings _settings;
        private readonly IRepository _repository;
        private readonly IStudentService _studentService;
        private Timer? _timer;
        private bool _disposed;

        public AutoSaveService(AppSettings settings, IRepository repository, IStudentService studentService)
        {
            _settings = settings;
            _repository = repository;
            _studentService = studentService;

            // 订阅设置更改事件
            _settings.PropertyChanged += OnSettingsChanged;

            // 记录服务实例化
            Log.Information("自动保存服务已创建");
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Log.Information("自动保存服务启动");
            SetupTimer();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            Log.Information("自动保存服务已停止");
            return Task.CompletedTask;
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppSettings.AutoSaveEnabled) ||
                e.PropertyName == nameof(AppSettings.SaveInterval))
            {
                Log.Debug("设置变更: {PropertyName}", e.PropertyName);
                SetupTimer();
            }
        }

        private void SetupTimer()
        {
            Log.Debug("重新配置自动保存定时器");
            _timer?.Dispose();

            if (_settings.AutoSaveEnabled)
            {
                Log.Information("启动自动保存定时器, 间隔: {Interval}分钟", _settings.SaveInterval);
                _timer = new Timer(SaveCallback, null,
                    TimeSpan.Zero,
                    TimeSpan.FromMinutes(_settings.SaveInterval));
            }
            else
            {
                Log.Information("自动保存功能已禁用");
            }
        }

        private void SaveCallback(object? state)
        {
            Log.Debug("开始自动保存数据...");

            try
            {
                // 获取学生数据
                var data = _studentService.GetAll();
                Log.Debug("获取到 {Count} 条学生数据", data.Count());

                // 保存数据
                _repository.Save(data, "students.json");
                Log.Information("学生数据保存成功");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "保存数据时发生错误");
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _timer?.Dispose();
                _settings.PropertyChanged -= OnSettingsChanged;
                _disposed = true;
                Log.Information("自动保存服务已释放");
            }
        }
    }
}