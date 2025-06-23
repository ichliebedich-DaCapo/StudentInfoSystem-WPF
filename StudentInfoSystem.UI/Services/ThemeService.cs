using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using StudentInfoSystem.UI.Effects;
namespace StudentInfoSystem.UI.Services;

public class ThemeService
{
    public enum ThemeMode { Light, Dark, Auto }
    public enum MaterialType { None, Acrylic, Mica, MicaAlt }

    public bool IsGlassEffectEnabled { get; set; } = true;
    public MaterialType CurrentMaterial { get; set; } = MaterialType.Mica;
    public ThemeMode CurrentTheme { get; set; } = ThemeMode.Auto;

    public void ApplyGlassEffect(Window window)
    {
        if (!IsGlassEffectEnabled) return;

        switch (CurrentMaterial)
        {
            case MaterialType.Mica:
                MicaEffect.Apply(window, GetThemeBrush());
                break;
            case MaterialType.Acrylic:
                //AcrylicEffect.Apply(window, Color.FromArgb(150, 255, 255, 255));
                break;
            case MaterialType.MicaAlt:
                //MicaEffect.ApplyAlt(window);
                break;
        }
    }

    private Color GetThemeBrush() =>
        CurrentTheme == ThemeMode.Dark ?
        Color.FromArgb(255, 32, 32, 32) :
        Color.FromArgb(255, 240, 240, 240);
}