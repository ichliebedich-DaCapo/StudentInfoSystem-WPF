// StudentInfoSystem.UI/Services/AutoSaveService.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
        private Timer? _timer;
        private bool _disposed;

        public AutoSaveService(AppSettings settings, IRepository repository)
        {
            _settings = settings;
            _repository = repository;
            _settings.PropertyChanged += OnSettingsChanged;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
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
            // 实际保存逻辑
            var data = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>().GetAll();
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