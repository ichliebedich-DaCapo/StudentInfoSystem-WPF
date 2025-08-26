using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using StudentInfoSystem.UI.Models;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace StudentInfoSystem.UI.ViewModels;

public class SettingsViewModel : INotifyPropertyChanged
{
    private readonly AppSettings _settings;
    public SettingsViewModel(AppSettings settings)
    {
        _settings = settings;

        // 初始化命令
        ResetSettingsCommand = new RelayCommand(ResetSettings);
        ExportDataCommand = new RelayCommand(ExportData);
        ImportDataCommand = new RelayCommand(ImportData);
    }
    private void ResetSettings()
    {
        // 重置到默认设置
        AutoSaveEnabled = true;
        SaveInterval = 15;

        MessageBox.Show("设置已重置为默认值", "重置成功",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }



    // 命令
    public ICommand ResetSettingsCommand { get; }
    public ICommand ExportDataCommand { get; }
    public ICommand ImportDataCommand { get; }




    private void ExportData()
    {
        // TODO: 实现数据导出逻辑
        MessageBox.Show("数据导出功能即将在下一版本实现", "功能开发中",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ImportData()
    {
        // TODO: 实现数据导入逻辑
        MessageBox.Show("数据导入功能即将在下一版本实现", "功能开发中",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    // INotifyPropertyChanged 实现
    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    // ============================ 后台绑定 ===========================

    // 直接绑定到单例设置
    // 背景图片启闭
    public bool IsBackgroundImageEnabled
    {
        get => _settings.IsBackgroundImageEnabled;
        set => _settings.IsBackgroundImageEnabled = value;
    }

    // 侧边栏按钮效果启闭
    public bool IsSideMenuButtonEffectEnabled
    {
        get => _settings.ButtonEffectVisibility == Visibility.Visible?true:false;
        
        set
        {
            _settings.ButtonEffectVisibility = value? Visibility.Visible:Visibility.Collapsed;
        }
    }

    // 自动保存
    public bool AutoSaveEnabled
    {
        get => _settings.AutoSaveEnabled;
        set => _settings.AutoSaveEnabled = value;
    }
    // 保存间隔
    public int SaveInterval
    {
        get => _settings.SaveInterval;
        //set => _settings.SaveInterval = value;
        set {
            Debug.WriteLine($"保存间隔已修改为{value}秒");
            _settings.SaveInterval = value;
        }
    }



}