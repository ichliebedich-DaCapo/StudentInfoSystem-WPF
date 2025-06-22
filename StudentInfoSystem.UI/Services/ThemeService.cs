using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Services
{
    public class ThemeService
    {
        public bool IsGlassEffectEnabled { get; private set; }
        public bool IsGpuRenderingEnabled { get; private set; }

        public event Action? ThemeChanged;

        public ThemeService()
        {
            // 加载保存的设置
            IsGlassEffectEnabled = true; // 默认开启
            IsGpuRenderingEnabled = RenderOptions.ProcessRenderMode == RenderMode.Default;
        }

        public void ToggleGlassEffect()
        {
            SetGlassEffect(!IsGlassEffectEnabled);
        }

        public void SetGlassEffect(bool enabled)
        {
            IsGlassEffectEnabled = enabled;
            ApplyGlassEffect(enabled);
            ThemeChanged?.Invoke();
        }

        public void SetGpuRendering(bool enabled)
        {
            IsGpuRenderingEnabled = enabled;
            RenderOptions.ProcessRenderMode = enabled
                ? RenderMode.Default
                : RenderMode.SoftwareOnly;
        }

        private void ApplyGlassEffect(bool enabled)
        {
            // 实际项目中这里会应用玻璃态效果
        }
    }
}