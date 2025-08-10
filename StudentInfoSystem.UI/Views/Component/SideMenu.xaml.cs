using System.Windows;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.Views.Component;

public partial class SideMenu : UserControl
{
    public SideMenu()
    {
        InitializeComponent();
    }

    // 定义菜单项点击事件
    public event RoutedEventHandler MenuItemClicked;

    // 处理所有菜单按钮的点击
    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            // 触发事件并传递Tag值作为菜单项标识
            MenuItemClicked?.Invoke(button.Tag, e);
        }
    }
}