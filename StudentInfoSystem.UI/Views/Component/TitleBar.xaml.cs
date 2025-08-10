using System.Windows;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.Views.Component;

public partial class TitleBar : UserControl
{
    public TitleBar()
    {
        InitializeComponent();
        UpdateTime();
    }

    // 窗口控制事件
    public event RoutedEventHandler? MinimizeClicked;
    public event RoutedEventHandler? MaximizeClicked;
    public event RoutedEventHandler? CloseClicked;

    private void Minimize_Click(object sender, RoutedEventArgs e) =>
        MinimizeClicked?.Invoke(this, e);

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        MaximizeClicked?.Invoke(this, e);

    private void Close_Click(object sender, RoutedEventArgs e) =>
        CloseClicked?.Invoke(this, e);

    // 更新时间显示
    private void UpdateTime()
    {
        TimeDisplay.Text = DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss");
        // 添加定时器更新逻辑（可选）
    }
}