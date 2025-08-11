using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentInfoSystem.UI.Models;



public class AppSettings : INotifyPropertyChanged
{
    // ===================================== 设置 ======================================

    private string _language = "zh-CN";
    private Dictionary<string, bool> _featureToggles = [];
    private double _uiScaling = 1.0;

    public event PropertyChangedEventHandler? PropertyChanged;

    [JsonIgnore]
    public Dictionary<string, bool> FeatureToggles
    {
        get => _featureToggles;
        set => SetField(ref _featureToggles, value);
    }

    private bool _isDarkTheme = true;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (SetField(ref _isDarkTheme, value))
            {
                // 主题改变时通知UI更新
                OnPropertyChanged();
            }
        }
    }

    public string Language
    {
        get => _language;
        set => SetField(ref _language, value);
    }

    public double UiScaling
    {
        get => _uiScaling;
        set => SetField(ref _uiScaling, value);
    }

    // 支持任意类型的数据存储
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    // 背景图片按钮是否启用

    private bool _isBackgroundImageEnabled = true;
    public bool IsBackgroundImageEnabled
    {
        get => _isBackgroundImageEnabled;
        set => SetField(ref _isBackgroundImageEnabled, value);
    }

    // ===================================== 配置信息 ======================================
}