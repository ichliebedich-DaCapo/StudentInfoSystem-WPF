using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using StudentInfoSystem.UI.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using ObservableObject = CommunityToolkit.Mvvm.ComponentModel.ObservableObject;

namespace StudentInfoSystem.UI.ViewModels;
// 新增选项类
public class SearchFieldOption
{
    public SearchField? Field { get; }
    public string DisplayName { get; }

    public SearchFieldOption(SearchField? field, string displayName)
    {
        Field = field;
        DisplayName = displayName;
    }
}

public class SortOptionOption
{
    public SortOption Option { get; }
    public string DisplayName { get; }

    public SortOptionOption(SortOption option, string displayName)
    {
        Option = option;
        DisplayName = displayName;
    }
}

public class StatisticsItem
{
    public string Title { get; set; }
    public int Value { get; set; }
}

public partial class StudentListViewModel : ObservableObject
{
    private readonly IStudentService _studentService;
    private AppSettings _settings;

    // 二级缓存：从_studentService里获取的数据引用
    [ObservableProperty]
    private IEnumerable<Student> _allStudents = [];


    // 三级缓存：当前页数据(把二级缓存分割为若干页)
    [ObservableProperty]
    private ObservableCollection<Student> _currentPageStudents = [];

    // 分页相关属性
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious), nameof(CanGoNext))]
    private int _currentPage = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious), nameof(CanGoNext))]
    private int _pageSize = 10;
    public List<int> PageSizes { get; } = [10, 20, 50, 100];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious), nameof(CanGoNext))]
    private int _totalPages;
    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private bool _canGoPrevious;
    [ObservableProperty]
    private bool _canGoNext;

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

    [ObservableProperty]
    private int _totalStudentsCount;

    [ObservableProperty]
    private int _totalCollegesCount;

    [ObservableProperty]
    private int _totalHometownsCount;

    [ObservableProperty]
    private int _totalDormitoriesCount;

    [ObservableProperty]
    private int _totalClassesCount;

    [ObservableProperty]
    private int _totalDepartmentsCount;

    [ObservableProperty]
    private ObservableCollection<StatisticsItem> _statisticsItems = new();

    // 添加下拉框选项列表（带中文描述）
    public List<SearchFieldOption> SearchFieldOptions { get; } =
    [
        new SearchFieldOption(null, "全部字段"),
        new SearchFieldOption(SearchField.StudentId, "学号"),
        new SearchFieldOption(SearchField.Name, "姓名"),
        new SearchFieldOption(SearchField.College, "学院"),
        new SearchFieldOption(SearchField.Department, "系"),
        new SearchFieldOption(SearchField.Class, "班级"),
        new SearchFieldOption(SearchField.Dormitory, "宿舍"),
        new SearchFieldOption(SearchField.Hometown, "籍贯地")
    ];

    public List<SortOptionOption> SortOptionOptions { get; } =
    [
        new SortOptionOption(SortOption.ByStudentId, "按学号"),
        new SortOptionOption(SortOption.ByCollege, "按学院"),
        new SortOptionOption(SortOption.ByDormitory, "按宿舍"),
        new SortOptionOption(SortOption.ByDepartment, "按系"),
        new SortOptionOption(SortOption.ByClass, "按班级")
    ];
    

    // 修改原有属性为可观察属性
    [ObservableProperty]
    private SearchFieldOption? _selectedSearchFieldOption;

    [ObservableProperty]
    private SortOptionOption? _selectedSortOptionOption;
    // 升序和降序选项
    [ObservableProperty]
    private bool _isSortOptionAscending;// 默认为升序

    partial void OnSelectedSearchFieldOptionChanged(SearchFieldOption? value)
    {
        SelectedSearchField = value?.Field;
        // 保存设置
        _settings.SavedSearchField = value?.Field;
        
    }

    partial void OnSelectedSortOptionOptionChanged(SortOptionOption? value)
    {
        if (value != null)
        {
            SelectedSortOption = value.Option;
            ApplySort();
            _settings.SavedSortOption = value.Option;
        }
    }
    // 当分页大小改变时自动刷新
    partial void OnPageSizeChanged(int value)
    {
        _settings.SavedPageSize = value;
        CurrentPage = 1;
        UpdatePagination();
        UpdateCurrentPage();
    }
    // 当排序字段改变时自动刷新
    partial void OnIsSortOptionAscendingChanged(bool value)
    {
        ApplySort();
        _settings.SavedIsSortOptionAscending = IsSortOptionAscending;
    }
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName is nameof(CurrentPage) or nameof(TotalPages))
        {
            UpdateNavigationProperties();
        }
    }
    private void LoadSettings()
    {
        // 加载分页大小
        var savedPageSize = _settings.SavedPageSize;
        PageSize = PageSizes.Contains(savedPageSize) ? savedPageSize : PageSizes.First(); // 使用默认值

        // 加载搜索字段
        var savedField = _settings.SavedSearchField;
        SelectedSearchFieldOption = SearchFieldOptions.FirstOrDefault(o => o.Field == savedField) ?? SearchFieldOptions[0];

        // 加载排序选项
        var savedOption = _settings.SavedSortOption;
        SelectedSortOptionOption = SortOptionOptions.FirstOrDefault(
            o => o.Option == savedOption) ?? SortOptionOptions[0];

        IsSortOptionAscending = _settings.SavedIsSortOptionAscending;
    }

    // 添加构造函数
    public StudentListViewModel(AppSettings settings)
    {
        _settings = settings;
        _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();
        CurrentPageStudents = [];

        LoadSettings();

        // 初始加载数据
        Task.Run(LoadDataAsync).ContinueWith(t =>
        {
            UpdatePagination();
            UpdateCurrentPage();
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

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
        IsLoading = true;
        _studentService.Sort(SelectedSortOption,IsSortOptionAscending);
        RefreshData();
        // ！明确知道刷新数据完成后会把IsLoading设置为false
    }

    // 统一刷新数据方法
    private async void RefreshData()
    {
        await LoadDataAsync();
    }

    // 修改加载数据方法
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            // 获取一级缓存数据（未过滤的原始数据）
            var primaryCache = await Task.Run(() => _studentService.GetAll());

            // 直接使用IEnumerable，不转换为List
            AllStudents = await Task.Run(() => _studentService.GetAllFiltered());

            // 计算统计信息
            TotalStudentsCount = primaryCache.Count;
            TotalCollegesCount = primaryCache.Select(s => s.College).Distinct().Count();
            TotalHometownsCount = primaryCache.Select(s => s.Hometown).Distinct().Count();
            TotalDormitoriesCount = primaryCache.Select(s => s.Dormitory).Distinct().Count();
            TotalClassesCount = primaryCache.Select(s => s.Class).Distinct().Count();
            TotalDepartmentsCount = primaryCache.Select(s => s.Department).Distinct().Count();
        }
        finally
        {
            UpdatePagination();

            StatisticsItems.Clear();
            StatisticsItems.Add(new StatisticsItem { Title = "学生总数", Value = TotalStudentsCount });
            StatisticsItems.Add(new StatisticsItem { Title = "学院总数", Value = TotalCollegesCount });
            StatisticsItems.Add(new StatisticsItem { Title = "生源地数", Value = TotalHometownsCount });
            StatisticsItems.Add(new StatisticsItem { Title = "宿舍楼数", Value = TotalDormitoriesCount });
            StatisticsItems.Add(new StatisticsItem { Title = "班级总数", Value = TotalClassesCount });
            StatisticsItems.Add(new StatisticsItem { Title = "专业总数", Value = TotalDepartmentsCount });

            UpdateCurrentPage();
            // ！明确知道UpdateCurrentPage会把IsLoading设置为false
        }
    }

    // 修改分页更新方法
    private void UpdatePagination()
    {
        // 使用延迟计数 - 只有需要时才计算总数
        TotalCount = AllStudents.Count();
        TotalPages = TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
        CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
    }

    // 修改当前页更新方法
    private void UpdateCurrentPage()
    {
        IsLoading = true;
        CurrentPageStudents.Clear();
        // 使用Skip/Take直接操作IEnumerable
        var pageItems = AllStudents
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize);

        foreach (var item in pageItems)
        {
            CurrentPageStudents.Add(item);
        }
        IsLoading = false;
    }

    // 修改分页命令
    [RelayCommand]
    private void PreviousPage()
    {
        if (!CanGoPrevious) return;
        CurrentPage--;
        UpdateCurrentPage();
    }

    [RelayCommand]
    private void NextPage()
    {
        if (!CanGoNext) return;
        CurrentPage++;
        UpdateCurrentPage(); // 只更新当前页数据
    }


    private void UpdateNavigationProperties()
    {
        CanGoPrevious = CurrentPage > 1;
        CanGoNext = CurrentPage < TotalPages;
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




    // 添加可搜索字段列表
    public IEnumerable<SearchField> SearchFields =>  Enum.GetValues(typeof(SearchField)).Cast<SearchField>();


    public List<SortOption> SortOptions { get; } = [.. Enum.GetValues(typeof(SortOption)).Cast<SortOption>()];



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


}