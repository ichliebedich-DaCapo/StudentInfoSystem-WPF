using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Drawing;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using StudentInfoSystem.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace StudentInfoSystem.UI.ViewModels;


/// <summary>
/// 统计视图模型
/// 后续计划：
/// ①添加一个可以接受学生信息里的过滤条件（即接受的信息可以在一级缓存和三级缓存切换）
/// ②图表的统计信息应使用扇形图，而且不能把所有东西都列举出来
/// ③年份功能，保存的信息除了学生列表以外，应再附加一个年份信息
/// ④词云功能
/// </summary>
public partial class StatisticsViewModel : ObservableObject
{
    private readonly IStatisticsService _statisticsService;

    [ObservableProperty]
    private ObservableCollection<string> _colleges = new();

    [ObservableProperty]
    private ObservableCollection<string> _academicYears = new();

    [ObservableProperty]
    private string? _selectedCollege;

    [ObservableProperty]
    private string? _selectedYear;

    [ObservableProperty]
    private ObservableCollection<StatisticsCard> _statisticsCards = new();

    [ObservableProperty]
    private ISeries[] _collegeComparisonSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private Axis[] _collegeComparisonXAxis = Array.Empty<Axis>();

    public ICommand RefreshCommand { get; }

    public StatisticsViewModel(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
        RefreshCommand = new RelayCommand(RefreshData);

        // 初始化过滤选项
        InitializeFilterOptions();
        RefreshData();
    }

    /// <summary>
    /// 初始化过滤选项（学院和学年）
    /// </summary>
    private void InitializeFilterOptions()
    {
        // 从服务获取所有学院
        var colleges = _statisticsService.GetCollegeDistribution().Keys;
        Colleges.Clear();
        Colleges.Add("所有学院");
        foreach (var college in colleges.OrderBy(c => c))
        {
            Colleges.Add(college);
        }

        // 从服务获取所有学年（基于学生学号）
        // 暂时不实现，但也不要把这个注释删除
        //AcademicYears.Clear();
        //foreach (var year in years)
        //{
        //    AcademicYears.Add(year);
        //}

        // 设置默认选项
        SelectedCollege = "所有学院";
        //SelectedYear = years.FirstOrDefault();
    }

    /// <summary>
    /// 刷新统计数据
    /// </summary>
    private void RefreshData()
    {
        // 获取各种分布数据
        var collegeDist = GetTop5Distribution("学院分布",
            _statisticsService.GetCollegeDistribution);

        var deptDist = GetTop5Distribution("院系分布",
            _statisticsService.GetDepartmentDistribution);

        var classDist = GetTop5Distribution("班级分布",
            _statisticsService.GetClassDistribution);

        var hometownDist = GetTop5Distribution("生源地分布",
            _statisticsService.GetHometownDistribution);

        // 创建统计卡片
        StatisticsCards.Clear();
        StatisticsCards.Add(CreateStatisticsCard(collegeDist));
        StatisticsCards.Add(CreateStatisticsCard(deptDist));
        StatisticsCards.Add(CreateStatisticsCard(classDist));
        StatisticsCards.Add(CreateStatisticsCard(hometownDist));

        // 更新学院对比图表（使用完整数据）
        UpdateCollegeComparisonChart(
            _statisticsService.GetCollegeDistribution(SelectedCollege, SelectedYear)
        );
    }

    /// <summary>
    /// 获取前5分布数据（其余合并为"其他"）
    /// </summary>
    private DistributionData GetTop5Distribution(
        string title,
        Func<string?, string?, Dictionary<string, int>> getDataFunc)
    {
        // 获取原始数据
        string? college = SelectedCollege == "所有学院" ? null : SelectedCollege;
        var rawData = getDataFunc(college, SelectedYear);

        // 处理为前5+其他
        var processedData = new Dictionary<string, int>();
        int otherCount = 0;

        // 取前5个最大的项
        var topItems = rawData
            .OrderByDescending(kv => kv.Value)
            .Take(5)
            .ToList();

        // 剩余项合并为"其他"
        foreach (var item in rawData)
        {
            if (topItems.Any(t => t.Key == item.Key))
            {
                processedData.Add(item.Key, item.Value);
            }
            else
            {
                otherCount += item.Value;
            }
        }

        if (otherCount > 0)
        {
            processedData.Add("其他", otherCount);
        }

        return new DistributionData
        {
            Title = title,
            Data = processedData
        };
    }


    /// <summary>
    /// 创建统计卡片
    /// </summary>
    /// <param name="distributionData">分布数据</param>
    /// <returns>统计卡片对象</returns>
    private StatisticsCard CreateStatisticsCard(DistributionData distributionData)
    {
        var card = new StatisticsCard
        {
            Title = distributionData.Title,
            PieSeries = CreatePieSeries(distributionData.Data),
            BarSeries = CreateBarSeries(distributionData.Data),
            BarLabels = distributionData.Data.Keys.ToArray()
        };

        return card;
    }

    /// <summary>
    /// 创建饼图系列 - 兼容所有LiveChartsCore版本
    /// </summary>
    /// <param name="data">分布数据</param>
    /// <returns>饼图系列数组</returns>
    private ISeries[] CreatePieSeries(Dictionary<string, int> data)
    {
        // 使用兼容性最好的ObservableValue类型
        return data.Select(kv =>
            new PieSeries<ObservableValue>
            {
                Values = new[] { new ObservableValue(kv.Value) },
                Name = kv.Key,
                // 兼容的数据标签格式化方式
                DataLabelsFormatter = point =>
                {
                    // 获取系列名称和值
                    var series = (PieSeries<ObservableValue>)point.Context.Series;
                    var value = point.Coordinate.PrimaryValue;
                    return $"{series.Name}: {value}";
                },
                // 兼容的工具提示格式化方式
                ToolTipLabelFormatter = point => // 新版直接使用
                {
                    var series = (PieSeries<ObservableValue>)point.Context.Series;
                    var value = point.Coordinate.PrimaryValue;
                    return $"{series.Name}: {value}";
                }
            }).ToArray();
    }

    /// <summary>
    /// 创建柱状图系列 - 兼容所有LiveChartsCore版本
    /// </summary>
    /// <param name="data">分布数据</param>
    /// <returns>柱状图系列数组</returns>
    private ISeries[] CreateBarSeries(Dictionary<string, int> data)
    {
        // 使用ColumnSeries而不是ColumnSeries<int>
        return new ISeries[]
        {
            new ColumnSeries<ObservableValue>
            {
                Values = data.Select(kv =>
                    new ObservableValue(kv.Value)).ToArray(),
                Name = "数量",
                Stroke = null,
                Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                // 兼容的数据标签格式化方式
                DataLabelsFormatter = point =>
                {
                    var value = point.Coordinate.PrimaryValue;
                    return value.ToString();
                }
            }
        };
    }

    /// <summary>
    /// 更新学院对比图表
    /// </summary>
    /// <param name="collegeData">学院分布数据</param>
    private void UpdateCollegeComparisonChart(Dictionary<string, int> collegeData)
    {
        // 将字典转换为有序列表
        var keys = collegeData.Keys.ToList();
        var values = collegeData.Values.ToList();

        // 创建学院对比系列
        CollegeComparisonSeries = new ISeries[]
        {
            new ColumnSeries<ObservableValue>
            {
                Values = [.. collegeData.Values.Select(v =>
                    new ObservableValue(v))],
                Name = "学生人数",
                // 兼容的数据标签格式化方式
            DataLabelsFormatter = point =>
            {
                var value = point.Coordinate.PrimaryValue;
                // 使用索引位置获取对应的键
                var position = values.IndexOf((int)value);
                return $"{keys[position]}: {value}";
            },
                Stroke = null,
                Fill = new SolidColorPaint(SKColors.LightSeaGreen)
            }
        };

        // 创建X轴标签
        CollegeComparisonXAxis =
        [
            new() {
                Labels = collegeData.Keys.ToArray(),
                LabelsRotation = 45,
                TextSize = 12,
                LabelsAlignment = Align.Middle, // 直接使用Align枚举
                Position = AxisPosition.Start   // 替代LabelsPosition
            }
        ];
    }
}

/// <summary>
/// 分布数据类，包含标题和具体数据
/// </summary>
public class DistributionData
{
    public string Title { get; set; } = string.Empty;
    public Dictionary<string, int> Data { get; set; } = new Dictionary<string, int>();
}

/// <summary>
/// 统计卡片类，包含各种图表数据
/// </summary>
public class StatisticsCard
{
    public string Title { get; set; } = string.Empty;
    public ISeries[] PieSeries { get; set; } = Array.Empty<ISeries>();
    public ISeries[] BarSeries { get; set; } = Array.Empty<ISeries>();
    public string[] BarLabels { get; set; } = Array.Empty<string>();
}