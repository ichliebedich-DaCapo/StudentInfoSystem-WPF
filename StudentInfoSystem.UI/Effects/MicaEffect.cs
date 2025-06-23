using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Effects;

public static class MicaEffect
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    public static void Apply(Window window, Color tintColor)
    {
        if (Environment.OSVersion.Version < new Version(10, 0, 22000)) return;

        var handle = new WindowInteropHelper(window).EnsureHandle();

        // 启用Mica效果 (Windows 11)
        int useMica = 1;
        DwmSetWindowAttribute(handle, 38 /*DWMWA_USE_HOSTBACKDROPBRUSH*/, ref useMica, sizeof(int));

        // 设置色调
        var brush = new SolidColorBrush(tintColor);
        brush.Opacity = 0.8;
        window.Background = brush;
    }
}
