using StudentInfoSystem.UI.ViewModels;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentInfoSystem.UI.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        // 窗口拖动方法
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        // 最小化
        private void MinimizeWindow(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        // 最大化/还原
        private void MaximizeWindow(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        // 关闭
        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // 菜单项点击处理
        private void SideMenu_MenuItemClicked(object sender, RoutedEventArgs e)
        {
            if (sender is string menuTag)
            {
                switch (menuTag)
                {
                    case "Input":
                        // 处理"输入学生信息"点击
                        Debug.WriteLine("Menu: Input");
                        break;
                    case "Sort":
                        // 处理"学生信息排序"点击
                        Debug.WriteLine("Menu: Sort");
                        break;
                    case "Edit":
                        // 处理"修改学生信息"点击
                        Debug.WriteLine("Menu: Edit");
                        break;
                    case "Delete":
                        // 处理"删除学生信息"点击
                        Debug.WriteLine("Menu: Delete");
                        break;
                    case "Search":
                        // 处理"查询学生信息"点击
                        Debug.WriteLine("Menu: Search");
                        break;
                    case "Statistics":
                        // 处理"统计信息"点击
                        Debug.WriteLine("Menu: Statistics");
                        break;
                    case "Settings":
                        // 处理"系统设置"点击
                        Debug.WriteLine("Menu: Settings");
                        break;
                }
            }
        }
    }
}