using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Effects
{
    public static class MicaEffect
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_MICA_EFFECT = 1029;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public static bool Apply(Window window, Color tintColor, bool darkTheme = true)
        {
            if (Environment.OSVersion.Version.Build < 22000) return false;

            var windowHandle = new WindowInteropHelper(window).EnsureHandle();

            // 启用深色模式
            int darkMode = darkTheme ? 1 : 0;
            DwmSetWindowAttribute(windowHandle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

            // 应用Mica效果
            int micaValue = 1;
            DwmSetWindowAttribute(windowHandle, DWMWA_MICA_EFFECT, ref micaValue, sizeof(int));

            // 设置透明背景
            window.Background = new SolidColorBrush(Color.FromArgb(1, tintColor.R, tintColor.G, tintColor.B));
            return true;
        }
    }
}