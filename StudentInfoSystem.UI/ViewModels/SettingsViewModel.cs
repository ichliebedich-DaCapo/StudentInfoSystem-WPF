using CommunityToolkit.Mvvm.ComponentModel;
using StudentInfoSystem.UI.Services;

namespace StudentInfoSystem.UI.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ThemeService _themeService;

        public SettingsViewModel(ThemeService themeService)
        {
            _themeService = themeService;

            // 同步UI与当前主题设置
            UseGlassEffect = _themeService.IsGlassEffectEnabled;
            UseGpuRendering = _themeService.IsGpuRenderingEnabled;
        }

        [ObservableProperty]
        private bool _useGlassEffect;

        [ObservableProperty]
        private bool _useGpuRendering;

        partial void OnUseGlassEffectChanged(bool value) =>
            _themeService.SetGlassEffect(value);

        partial void OnUseGpuRenderingChanged(bool value) =>
            _themeService.SetGpuRendering(value);
    }
}