using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace StudentInfoSystem.UI.Views.Component;

public partial class SideMenu : UserControl
{

    private Button _selectedButton;
    public SideMenu()
    {
        InitializeComponent();
        // 设置默认选中的按钮
        _selectedButton = StudentListButton;
        SetSelectedButton(StudentListButton);
    }

    // 定义菜单项点击事件
    public event RoutedEventHandler? MenuItemClicked;

    // 处理所有菜单按钮的点击
    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            // 更新选中的按钮
            SetSelectedButton(button);
            // 触发事件并传递Tag值作为菜单项标识
            MenuItemClicked?.Invoke(button.Name, e);
        }
    }


    // 设置选中的按钮
    private void SetSelectedButton(Button button)
    {
        // 清除之前选中的按钮状态
        if (_selectedButton != null)
        {
            // 重置为默认样式
            _selectedButton.ClearValue(Button.BackgroundProperty);
            _selectedButton.ClearValue(Button.ForegroundProperty);
            _selectedButton.ClearValue(Button.EffectProperty);
        }

        // 应用选中状态样式
        button.Background = (Brush)FindResource("PrimaryHueMidBrush");
        button.Foreground = Brushes.White;
        button.Effect = new DropShadowEffect
        {
            BlurRadius = 12,
            Opacity = 0.5,
            ShadowDepth = 3,
            Color = (Color)FindResource("PrimaryHueMidColor")
        };

        _selectedButton = button;
    }


    // 设置当前选中的菜单项
    private void SetSelectedMenu(string menuTag)
    {
        Button targetButton = menuTag switch
        {
            "studentList" => StudentListButton,
            "statistics" => StatisticsButton,
            "settings" => SettingsButton,
            _ => StudentListButton
        };
        SetSelectedButton(targetButton);
    }
}