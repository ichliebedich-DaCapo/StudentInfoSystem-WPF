// StudentInfoSystem.UI/Services/AutoSaveService.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.UI.Models;
using System.ComponentModel;
using System.Diagnostics;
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

        public AutoSaveService(AppSettings settings, IRepository repository,IStudentService studentService)
        {
            _settings = settings;
            _repository = repository;
            _studentService = studentService; // 保存引用
            // 订阅设置更改事件
            _settings.PropertyChanged += OnSettingsChanged;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Debug.WriteLine("启动自动保存服务");
            SetupTimer();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppSettings.AutoSaveEnabled) ||
                e.PropertyName == nameof(AppSettings.SaveInterval))
            {
                SetupTimer();
            }
        }

        private void SetupTimer()
        {
            Debug.WriteLine("启动定时器...");
            _timer?.Dispose();

            if (_settings.AutoSaveEnabled)
            {
                _timer = new Timer(SaveCallback, null,
                    TimeSpan.Zero,
                    TimeSpan.FromMinutes(_settings.SaveInterval));
            }
        }

        private void SaveCallback(object? state)
        {
            Debug.WriteLine("开始保存数据...");
            // 实际保存逻辑
            var data = _studentService.GetAll();
            _repository.Save(data, "students.json");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _timer?.Dispose();
                _settings.PropertyChanged -= OnSettingsChanged;
                _disposed = true;
            }
        }
    }
}