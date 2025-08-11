using StudentInfoSystem.UI.Utils;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace StudentInfoSystem.UI.Models;



public class AppSettings : INotifyPropertyChanged
{
    private static readonly Lazy<AppSettings> _lazyInstance = new(() =>
    {
        try
        {
            return JsonSettings.Load<AppSettings>();
        }
        catch
        {
            return new AppSettings(); // 降级处理
        }
    });
    public static AppSettings Instance => _lazyInstance.Value;

    // 所有属性都需要实现属性变更通知

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        AutoSave();
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    // 自动保存方法
    private CancellationTokenSource? _saveToken;
    private async void AutoSave()
    {
        _saveToken?.Cancel();
        _saveToken = new CancellationTokenSource();

        try
        {
            await Task.Delay(500, _saveToken.Token);
            await JsonSettings.SaveAsync(this);
        }
        catch (TaskCanceledException) { /* 正常取消 */ }
    }
    // ===================================== 设置 ======================================


    private string _language = "zh-CN";
    private Dictionary<string, bool> _featureToggles = [];
    private double _uiScaling = 1.0;


    [JsonIgnore]
    public Dictionary<string, bool> FeatureToggles
    {
        get => _featureToggles;
        set => SetField(ref _featureToggles, value);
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



    

    private bool _isDarkTheme = true;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set => SetField(ref _isDarkTheme, value);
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