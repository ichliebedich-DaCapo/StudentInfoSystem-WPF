using StudentInfoSystem.UI.Effects;
using StudentInfoSystem.UI.Views.Controls;
using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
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


    private void UpdateAllGlassCards()
    {
        var windows = Application.Current.Windows.OfType<Window>();
        foreach (var window in windows)
        {
            UpdateGlassCards(window);
        }
    }

    private void UpdateGlassCards(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is GlassCard glassCard)
            {
                UpdateGlassCardProperties(glassCard);
            }
            else
            {
                UpdateGlassCards(child);
            }
        }
    }

    private void UpdateGlassCardProperties(GlassCard glassCard)
    {
        switch (CurrentMaterial)
        {
            case MaterialType.Mica:
                glassCard.BlurRadius = 20;
                glassCard.GlassOpacity = 0.7;
                glassCard.Elevation = 8;
                break;
            case MaterialType.Acrylic:
                glassCard.BlurRadius = 25;
                glassCard.GlassOpacity = 0.8;
                glassCard.Elevation = 5;
                break;
            case MaterialType.MicaAlt:
                glassCard.BlurRadius = 15;
                glassCard.GlassOpacity = 0.9;
                glassCard.Elevation = 10;
                break;
        }
    }

    public void UpdateThemeResources()
    {
        var app = Application.Current;
        app.Resources["PrimaryBrush"] = new SolidColorBrush(GetThemeColor());
        app.Resources["SecondaryBrush"] = new SolidColorBrush(AdjustColor(GetThemeColor(), -20));

        UpdateAllGlassCards();
    }

    private Color GetThemeColor() =>
        CurrentTheme == ThemeMode.Dark ?
        Colors.Black :
        Colors.White;

    private Color AdjustColor(Color color, int adjustment)
    {
        return Color.FromArgb(
            color.A,
            (byte)Math.Clamp(color.R + adjustment, 0, 255),
            (byte)Math.Clamp(color.G + adjustment, 0, 255),
            (byte)Math.Clamp(color.B + adjustment, 0, 255));
    }
}