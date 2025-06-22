using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;

namespace StudentInfoSystem.UI.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ThemeService _themeService;

        [ObservableProperty]
        private object? _currentViewModel;

        public MainViewModel(IServiceProvider serviceProvider, ThemeService themeService)
        {
            _serviceProvider = serviceProvider;
            _themeService = themeService;

            // 默认页面
            NavigateTo("students");
        }

        [RelayCommand]
        private void NavigateTo(string destination)
        {
            switch (destination)
            {
                case "students":
                    CurrentViewModel = _serviceProvider.GetRequiredService<StudentListViewModel>();
                    break;
                case "settings":
                    CurrentViewModel = _serviceProvider.GetRequiredService<SettingsViewModel>();
                    break;
            }
        }

        [RelayCommand]
        private void ToggleGlassEffect() =>
            _themeService.ToggleGlassEffect();
    }
}