using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;

namespace StudentInfoSystem.UI.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<StatisticsCard> StatisticsCards { get; } = new();
        public ObservableCollection<FilterOption> Colleges { get; } = new();
        public ObservableCollection<FilterOption> AcademicYears { get; } = new();

        private FilterOption _selectedCollege;
        public FilterOption SelectedCollege
        {
            get => _selectedCollege;
            set
            {
                if (_selectedCollege != value)
                {
                    _selectedCollege = value;
                    OnPropertyChanged();
                    RefreshData();
                }
            }
        }

        private FilterOption _selectedYear;
        public FilterOption SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear != value)
                {
                    _selectedYear = value;
                    OnPropertyChanged();
                    RefreshData();
                }
            }
        }

        public ICommand RefreshCommand => new RelayCommand(RefreshData);

        public ISeries[] CollegeComparisonSeries { get; private set; } = Array.Empty<ISeries>();
        public Axis[] CollegeComparisonXAxis { get; private set; } = Array.Empty<Axis>();

        public StatisticsViewModel()
        {
            InitializeFilterOptions();
            InitializeCards();
            InitializeCollegeComparison();
        }

        private void InitializeFilterOptions()
        {
            // 初始化学院筛选选项
            Colleges.Add(new FilterOption(1, "全部学院"));
            Colleges.Add(new FilterOption(2, "计算机学院"));
            Colleges.Add(new FilterOption(3, "软件学院"));
            Colleges.Add(new FilterOption(4, "人工智能学院"));
            Colleges.Add(new FilterOption(5, "电子信息学院"));
            Colleges.Add(new FilterOption(6, "机械工程学院"));

            SelectedCollege = Colleges.First();

            // 初始化年级筛选选项
            AcademicYears.Add(new FilterOption(1, "全部年级"));
            AcademicYears.Add(new FilterOption(2, "2020级"));
            AcademicYears.Add(new FilterOption(3, "2021级"));
            AcademicYears.Add(new FilterOption(4, "2022级"));
            AcademicYears.Add(new FilterOption(5, "2023级"));

            SelectedYear = AcademicYears.First();
        }

        private void InitializeCards()
        {
            // 学院分布 - 饼图
            StatisticsCards.Add(new StatisticsCard
            {
                Title = "学院分布",
                PieSeries = new ISeries[]
                {
                    new PieSeries<double> { Values = new[] { 30d }, Name = "计算机学院" },
                    new PieSeries<double> { Values = new[] { 25d }, Name = "软件学院" },
                    new PieSeries<double> { Values = new[] { 20d }, Name = "人工智能学院" },
                    new PieSeries<double> { Values = new[] { 15d }, Name = "电子信息学院" },
                    new PieSeries<double> { Values = new[] { 10d }, Name = "机械工程学院" }
                }
            });

            // 年级分布 - 柱状图
            StatisticsCards.Add(new StatisticsCard
            {
                Title = "年级分布",
                CartesianSeries = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Values = new double[] { 120, 95, 80, 60 },
                        Name = "学生人数",
                        Fill = new SolidColorPaint(SKColor.Parse("#BB86FC"))
                    }
                },
                XAxes = new[]
                {
                    new Axis
                    {
                        Labels = new[] { "2020级", "2021级", "2022级", "2023级" },
                        LabelsRotation = 0,
                        TextSize = 12
                    }
                },
                YAxes = new[]
                {
                    new Axis
                    {
                        Labeler = value => value.ToString("N0")
                    }
                }
            });

            // 性别比例 - 横向柱状图
            StatisticsCards.Add(new StatisticsCard
            {
                Title = "性别比例",
                CartesianSeries = new ISeries[]
                {
                    new RowSeries<double>
                    {
                        Values = new double[] { 180, 140 },
                        Name = "人数",
                        Fill = new SolidColorPaint(SKColor.Parse("#03DAC6"))
                    }
                },
                YAxes = new[]
                {
                    new Axis
                    {
                        Labels = new[] { "男", "女" },
                        ShowSeparatorLines = false
                    }
                },
                XAxes = new[]
                {
                    new Axis
                    {
                        Labeler = value => value.ToString("N0")
                    }
                }
            });

            // 宿舍使用率 - 折线图
            StatisticsCards.Add(new StatisticsCard
            {
                Title = "宿舍使用率",
                CartesianSeries = new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Values = new double[] { 85, 90, 92, 95, 93 },
                        Name = "使用率 (%)",
                        Stroke = new SolidColorPaint(SKColor.Parse("#CF6679"), 3),
                        Fill = null,
                        GeometrySize = 8
                    }
                },
                XAxes = new[]
                {
                    new Axis
                    {
                        Labels = new[] { "3月", "4月", "5月", "6月", "7月" },
                        TextSize = 12
                    }
                },
                YAxes = new[]
                {
                    new Axis
                    {
                        Labeler = value => $"{value}%",
                        MinLimit = 0,
                        MaxLimit = 100
                    }
                }
            });
        }

        private void InitializeCollegeComparison()
        {
            // 学院对比分析数据
            CollegeComparisonSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = new double[] { 150, 120, 100, 90, 80 },
                    Name = "学生人数",
                    Fill = new SolidColorPaint(SKColor.Parse("#018786"))
                }
            };

            CollegeComparisonXAxis =
            [
                new Axis
                {
                    Labels = ["计算机学院", "软件学院", "人工智能学院", "电子信息学院", "机械工程学院"],
                    LabelsRotation = 15,
                    TextSize = 12
                }
            ];
        }

        private void RefreshData()
        {
            // 实际项目中这里应调用数据服务
            // 根据 SelectedCollege 和 SelectedYear 过滤数据

            // 模拟数据刷新
            StatisticsCards.Clear();
            InitializeCards();

            InitializeCollegeComparison();
            OnPropertyChanged(nameof(CollegeComparisonSeries));
            OnPropertyChanged(nameof(CollegeComparisonXAxis));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class StatisticsCard
    {
        public string Title { get; set; } = string.Empty;
        public ISeries[] PieSeries { get; set; } = Array.Empty<ISeries>();
        public ISeries[] CartesianSeries { get; set; } = Array.Empty<ISeries>();
        public Axis[] XAxes { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxes { get; set; } = Array.Empty<Axis>();
    }

    public class FilterOption
    {
        public int Id { get; }
        public string Name { get; }

        public FilterOption(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => Name;
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();

        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}