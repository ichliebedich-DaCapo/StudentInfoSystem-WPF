using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using ObservableObject = CommunityToolkit.Mvvm.ComponentModel.ObservableObject;

namespace StudentInfoSystem.UI.ViewModels;

public partial class StudentListViewModel : ObservableObject
{
    private readonly IStudentService _studentService;

    // 二级缓存：从_studentService里获取的数据引用
    [ObservableProperty]
    private IEnumerable<Student> _allStudents = [];


    // 三级缓存：当前页数据(把二级缓存分割为若干页)
    [ObservableProperty]
    private ObservableCollection<Student> _currentPageStudents = [];

    // 分页相关属性
    [ObservableProperty]
    private int _currentPage = 1;
    [ObservableProperty]
    private int _pageSize = 10;
    [ObservableProperty]
    private int _totalPages;
    [ObservableProperty]
    private int _totalCount;

    // 搜索条件
    [ObservableProperty]
    private SearchField? _selectedSearchField;
    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    // 排序
    [ObservableProperty]
    private SortOption _selectedSortOption = SortOption.ByStudentId;

    // 加载状态
    [ObservableProperty]
    private bool _isLoading;


    // 添加分页相关属性和命令
    public bool CanGoPrevious => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;

    public List<int> PageSizes => [5, 10, 20, 50];


    private void UpdatePagination()
    {
        TotalCount = AllStudents.Count();
        TotalPages = TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);

        // 确保当前页在有效范围内
        CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
    }
    private void UpdateCurrentPage()
    {
        // 清空现有集合而不是创建新实例
        CurrentPageStudents.Clear();

        var pageItems = AllStudents
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize);

        foreach (var item in pageItems)
        {
            CurrentPageStudents.Add(item);
        }
    }
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            AllStudents = await Task.Run(() => _studentService.GetAllFiltered());
        }
        finally
        {
            IsLoading = false;
        }
    }


    // 当任何过滤条件变化时自动刷新
    partial void OnPageSizeChanged(int value)
    {
        // 重置当前页到第一页
        CurrentPage = 1;
    }
}

public partial class StudentListViewModel
{

    // 添加可搜索字段列表
    public IEnumerable<SearchField> SearchFields =>  Enum.GetValues(typeof(SearchField)).Cast<SearchField>();

    public StudentListViewModel()
    {
        _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();

        // 初始化为空集合
        CurrentPageStudents = [];

        // 改为异步加载
        Task.Run(LoadDataAsync);
    }

    public List<SortOption> SortOptions { get; } = Enum.GetValues(typeof(SortOption)).Cast<SortOption>().ToList();



    [RelayCommand]
    private void ShowAddDialog()
    {
        //var dialog = new StudentEditDialog();
        //if (dialog.ShowDialog() == true)
        //{
        //    _studentService.Add(dialog.Student);
        //    RefreshData();
        //}
    }

    [RelayCommand]
    private void ShowEditDialog(Student student)
    {
        //var dialog = new StudentEditDialog(student);
        //if (dialog.ShowDialog() == true)
        //{
        //    _studentService.Update(dialog.Student);
        //    RefreshData();
        //}
    }

    [RelayCommand]
    private void DeleteStudent(Student student)
    {
        if (MessageBox.Show($"确定删除学生 {student.Name}?", "确认",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            _studentService.Delete(student.Id);
        }
    }

    [RelayCommand]
    private void AddStudent()
    {
        // 打开添加窗口
        //var dialog = new StudentEditDialog();
        //if (dialog.ShowDialog() == true)
        //{
        //    _studentService.Add(dialog.Student);
        //    RefreshData();
        //}
    }

    [RelayCommand]
    private void EditStudent(Student student)
    {
        //var dialog = new StudentEditDialog(student);
        //if (dialog.ShowDialog() == true)
        //{
        //    _studentService.Update(dialog.Student);
        //    RefreshData();
        //}
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CanGoPrevious) CurrentPage--;
        UpdateCurrentPage();
    }

    [RelayCommand]
    private void NextPage()
    {
        if (CanGoNext) CurrentPage++;
        UpdateCurrentPage();
    }
}