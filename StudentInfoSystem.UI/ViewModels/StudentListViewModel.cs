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
    private readonly IQueryService _queryService;

    // 一级缓存：从文件加载的原始数据
    [ObservableProperty]
    private List<Student> _allStudents = new();

    // 二级缓存：搜索/过滤后的数据
    [ObservableProperty]
    private List<Student> _filteredStudents = new();

    // 三级缓存：当前页数据
    [ObservableProperty]
    private ObservableCollection<Student> _currentPageStudents = new();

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


    // 添加分页相关属性和命令
    public bool CanGoPrevious => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;

    public List<int> PageSizes => new List<int> { 5, 10, 20, 50 };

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

    partial void OnPageSizeChanged(int value)
    {
        // 重置当前页到第一页
        CurrentPage = 1;
        ApplyFilters();
    }

    private void LoadData()
    {
        // 从服务获取所有学生（一级缓存）
        AllStudents = _studentService.GetAll().ToList();

        // 初始过滤排序（二级缓存）
        ApplyFilters();
    }


    private void UpdateCurrentPage()
    {
        CurrentPageStudents = new ObservableCollection<Student>(
            FilteredStudents
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
        );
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
    private void DeleteStudent(Student student)
    {
        if (MessageBox.Show($"确定删除学生 {student.Name}?", "确认",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            _studentService.Delete(student.Id);
            RefreshData();
        }
    }

    private void RefreshData()
    {
        // 重新加载数据（文件变化后）
        AllStudents = _studentService.GetAll().ToList();
        ApplyFilters();
    }

    [ObservableProperty]
    private bool _isLoading;

    [RelayCommand]
    private async Task LoadStudentsAsync()
    {
        IsLoading = true;
        try
        {
            // 从服务获取所有学生（一级缓存）
            var students = await Task.Run(() => _studentService.GetAll());
            AllStudents = students.ToList();
            ApplyFilters();
        }
        finally
        {
            IsLoading = false;
        }
    }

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

    // 强化ApplyFilters方法
    private void ApplyFilters()
    {
        if (AllStudents == null || !AllStudents.Any()) return;

        // 应用搜索
        var criteria = new SearchCriteria
        {
            Field = SelectedSearchField,
            Keyword = SearchKeyword
        };
        FilteredStudents = _queryService.Search(criteria).ToList();

        // 应用排序
        FilteredStudents = _queryService.Sort(_selectedSortOption).ToList();

        // 更新分页
        UpdatePagination();
        UpdateCurrentPage();
    }

    private void UpdatePagination()
    {
        TotalCount = FilteredStudents.Count;
        TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
        if (CurrentPage > TotalPages && TotalPages > 0)
            CurrentPage = TotalPages;
    }

    // 当任何过滤条件变化时自动刷新
    partial void OnSelectedSearchFieldChanged(SearchField? value) => ApplyFilters();
    partial void OnSearchKeywordChanged(string value) => ApplyFilters();
    partial void OnSelectedSortOptionChanged(SortOption value) => ApplyFilters();
}

// StudentListViewModel.cs
public partial class StudentListViewModel
{

    // 添加可搜索字段列表
    public IEnumerable<SearchField> SearchFields =>  Enum.GetValues(typeof(SearchField)).Cast<SearchField>();

    public StudentListViewModel()
    {
        _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();
        _queryService = Bootstrapper.AppHost.Services.GetRequiredService<IQueryService>();
        LoadData();
    }

    public List<SortOption> SortOptions { get; } = Enum.GetValues(typeof(SortOption)).Cast<SortOption>().ToList();
    // 修改排序选项属性为可观察属性
    [ObservableProperty]
    private SortOption _selectedSortOption = SortOption.ByStudentId;

}