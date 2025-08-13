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

    // 添加选中的学生属性
    [ObservableProperty]
    private Student? _selectedStudent;

    // 添加搜索命令
    [RelayCommand]
    private void ApplySearch()
    {
        var criteria = new SearchCriteria
        {
            Keyword = SearchKeyword,
            Field = SelectedSearchField
        };

        _studentService.Search(criteria);
        RefreshData();
    }

    // 添加排序命令
    [RelayCommand]
    private void ApplySort()
    {
        _studentService.Sort(SelectedSortOption);
        RefreshData();
    }

    // 统一刷新数据方法
    private async void RefreshData()
    {
        await LoadDataAsync();
        UpdatePagination();
        UpdateCurrentPage();
    }

    // 修改加载数据方法
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            // 使用服务获取过滤后的数据
            AllStudents = await Task.Run(() => _studentService.GetAllFiltered().ToList());
        }
        finally
        {
            IsLoading = false;
        }
    }

    // 修改分页更新方法
    private void UpdatePagination()
    {
        TotalCount = AllStudents.Count();
        TotalPages = TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);

        // 确保当前页在有效范围内
        if (CurrentPage > TotalPages || CurrentPage < 1)
        {
            CurrentPage = TotalPages == 0 ? 1 : Math.Clamp(CurrentPage, 1, TotalPages);
        }
    }

    // 修改当前页更新方法
    private void UpdateCurrentPage()
    {
        CurrentPageStudents.Clear();

        if (AllStudents.Any())
        {
            var pageItems = AllStudents
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize);

            foreach (var item in pageItems)
            {
                CurrentPageStudents.Add(item);
            }
        }
    }

    // 当分页大小改变时自动刷新
    partial void OnPageSizeChanged(int value)
    {
        CurrentPage = 1;
        UpdatePagination();
        UpdateCurrentPage();
    }

    // 添加构造函数
    public StudentListViewModel()
    {
        _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();
        CurrentPageStudents = [];

        // 初始加载数据
        Task.Run(LoadDataAsync).ContinueWith(t =>
        {
            UpdatePagination();
            UpdateCurrentPage();
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    // 修改命令实现
    [RelayCommand]
    private void AddStudent()
    {
        // 实际项目中应该打开对话框
        var newStudent = new Student
        {
            Id = "20230001",
            Name = "新学生",
            Gender = Gender.Male,
            College = "计算机学院"
        };

        _studentService.Add(newStudent);
        RefreshData();
    }

    [RelayCommand]
    private void EditStudent(Student student)
    {
        // 实际项目中应该打开对话框
        student.Name = $"已编辑_{student.Name}";
        _studentService.Update(student);
        RefreshData();
    }

    [RelayCommand]
    private void DeleteStudent(Student student)
    {
        _studentService.Delete(student.Id);
        RefreshData();
    }

    // 添加导航命令
    [RelayCommand]
    private void GoToFirstPage()
    {
        CurrentPage = 1;
        UpdateCurrentPage();
    }

    [RelayCommand]
    private void GoToLastPage()
    {
        CurrentPage = TotalPages;
        UpdateCurrentPage();
    }

    // 更新分页导航属性
    public bool CanGoPrevious => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;



    public List<int> PageSizes => [5, 10, 20, 50];


}

public partial class StudentListViewModel
{

    // 添加可搜索字段列表
    public IEnumerable<SearchField> SearchFields =>  Enum.GetValues(typeof(SearchField)).Cast<SearchField>();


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