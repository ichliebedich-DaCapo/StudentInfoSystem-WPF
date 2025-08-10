using System.Windows.Controls;
using StudentInfoSystem.UI.ViewModels;

namespace StudentInfoSystem.UI.Views.Pages;

public partial class StatisticsView : UserControl
{
    public StatisticsView()
    {
        InitializeComponent();
        DataContext = new StatisticsViewModel();
    }
}