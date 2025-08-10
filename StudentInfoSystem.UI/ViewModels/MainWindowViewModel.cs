using StudentInfoSystem.UI.Views.Pages;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    // 使用null!告诉编译器我们会确保非空
    private Dictionary<string, UserControl> _pageCache = null!;
    private UserControl _currentPage = null!;

    // 匹配接口的可空声明
    public event PropertyChangedEventHandler? PropertyChanged;

    public MainWindowViewModel()
    {
        _pageCache = []; // 明确初始化
        DefaultNavigation();
    }

    public UserControl CurrentPage
    {
        get => _currentPage;
        set
        {
            if (_currentPage != value)
            {
                _currentPage = value;
                OnPropertyChanged();
            }
        }
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // ============================= 私有成员函数 =============================
    private void DefaultNavigation()
    {
        ExecuteNavigation("studentList");
    }


    // ============================= 公共函数 =============================
    public void ExecuteNavigation(string pageKey)
    {
        if (!_pageCache.TryGetValue(pageKey, out var page))
        {
            page = pageKey switch
            {
                "studentList" => new DefaultView(),
                "statistics" => new StatisticsView(), // 新增统计视图
                "settings" => new SettingsView(),
                _ => new DefaultView()
            };
            _pageCache[pageKey] = page;
        }
        CurrentPage = page;
    }


}