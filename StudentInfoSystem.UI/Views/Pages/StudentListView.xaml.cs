using StudentInfoSystem.UI.ViewModels;
using System.Windows.Controls;
using StudentInfoSystem.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace StudentInfoSystem.UI.Views.Pages;

public partial class StudentListView : UserControl
{
    private StudentListViewModel _viewModel;
    public StudentListView()
    {
        InitializeComponent();
        _viewModel = new StudentListViewModel();
        DataContext = _viewModel;
        LoadData();
    }

    private void LoadData()
    {
        // 加载数据逻辑
        StudentDataGrid.Items.Add(new { Id = "20230001", Name = "张三", College = "计算机学院", Class = "CS2001", Dormitory = "A101" });
        StudentDataGrid.Items.Add(new { Id = "20230002", Name = "李四", College = "软件学院", Class = "SE2002", Dormitory = "B205" });
        StudentDataGrid.Items.Add(new { Id = "20230003", Name = "王五", College = "人工智能学院", Class = "AI2003", Dormitory = "C301" });
    }
}