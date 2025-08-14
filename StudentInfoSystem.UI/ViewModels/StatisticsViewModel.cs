using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace StudentInfoSystem.UI.ViewModels
{
    public class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticsService _statisticsService;

        private College _selectedCollege;
        private AcademicYear _selectedYear;
        private ISeries[] _collegeComparisonSeries;
        private Axis[] _collegeComparisonXAxis;

        public ObservableCollection<College> Colleges { get; } = new();
        public ObservableCollection<AcademicYear> AcademicYears { get; } = new();
        public ObservableCollection<StatisticsCard> StatisticsCards { get; } = new();

        public College SelectedCollege
        {
            get => _selectedCollege;
            set => SetProperty(ref _selectedCollege, value);
        }

        public AcademicYear SelectedYear
        {
            get => _selectedYear;
            set => SetProperty(ref _selectedYear, value);
        }

        public ISeries[] CollegeComparisonSeries
        {
            get => _collegeComparisonSeries;
            set => SetProperty(ref _collegeComparisonSeries, value);
        }

        public Axis[] CollegeComparisonXAxis
        {
            get => _collegeComparisonXAxis;
            set => SetProperty(ref _collegeComparisonXAxis, value);
        }

        public ICommand RefreshCommand { get; }

        public StatisticsViewModel(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
            RefreshCommand = new RelayCommand(RefreshData);
            LoadFilterOptions();
            RefreshData();
        }

        private void LoadFilterOptions()
        {
            Colleges.Add(new College(1, "计算机学院"));
            Colleges.Add(new College(2, "文学院"));

            AcademicYears.Add(new AcademicYear(2023, "2023-2024学年"));
            AcademicYears.Add(new AcademicYear(2022, "2022-2023学年"));

            SelectedCollege = Colleges.FirstOrDefault();
            SelectedYear = AcademicYears.FirstOrDefault();
        }

        private void RefreshData()
        {
            var collegeData = _statisticsService.GetCollegeDistribution();
            var departmentData = _statisticsService.GetDepartmentDistribution();
            var classData = _statisticsService.GetClassDistribution();
            var hometownData = _statisticsService.GetHometownDistribution();

            StatisticsCards.Clear();

            StatisticsCards.Add(new StatisticsCard(
                "学院分布",
                CreatePieSeries(collegeData),
                CreateBarSeries(collegeData)
            ));

            StatisticsCards.Add(new StatisticsCard(
                "系分布",
                CreatePieSeries(departmentData),
                CreateBarSeries(departmentData)
            ));

            StatisticsCards.Add(new StatisticsCard(
                "班级分布",
                CreatePieSeries(classData),
                CreateBarSeries(classData)
            ));

            StatisticsCards.Add(new StatisticsCard(
                "生源地分布",
                CreatePieSeries(hometownData),
                CreateBarSeries(hometownData)
            ));

            UpdateCollegeComparisonChart(collegeData);
        }

        private ObservableCollection<ISeries> CreatePieSeries(Dictionary<string, int> data)
        {
            var series = new ObservableCollection<ISeries>();
            int colorIndex = 0;

            foreach (var item in data)
            {
                series.Add(new PieSeries<int>
                {
                    Values = [item.Value],
                    Name = item.Key,
                    Fill = new SolidColorPaint(GetChartColor(colorIndex++)),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White)
                });
            }

            return series;
        }

        private ObservableCollection<ISeries> CreateBarSeries(Dictionary<string, int> data)
        {
            return new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Values = data.Values.ToArray(),
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    Fill = new SolidColorPaint(SKColors.CornflowerBlue)
                }
            };
        }

        private void UpdateCollegeComparisonChart(Dictionary<string, int> collegeData)
        {
            CollegeComparisonSeries =
            [
                new ColumnSeries<int>
                {
                    Values = collegeData.Values.ToArray(),
                    Name = "学生人数",
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black)
                }
            ];

            CollegeComparisonXAxis =
            [
                new Axis
                {
                    Labels = collegeData.Keys.ToArray(),
                    LabelsRotation = 45,
                    TextSize = 12
                }
            ];
        }

        private SKColor GetChartColor(int index)
        {
            var colors = new[]
            {
                SKColors.CornflowerBlue,
                SKColors.LightGreen,
                SKColors.Orange,
                SKColors.Violet,
                SKColors.Tomato
            };
            return colors[index % colors.Length];
        }
    }

    public class College
    {
        public int Id { get; }
        public string Name { get; }

        public College(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    public class AcademicYear
    {
        public int Year { get; }
        public string Name { get; }

        public AcademicYear(int year, string name)
        {
            Year = year;
            Name = name;
        }
    }

    public class StatisticsCard
    {
        public string Title { get; }
        public ObservableCollection<ISeries> PieSeries { get; }
        public ObservableCollection<ISeries> CartesianSeries { get; }

        public StatisticsCard(string title,
                             ObservableCollection<ISeries> pieSeries,
                             ObservableCollection<ISeries> cartesianSeries)
        {
            Title = title;
            PieSeries = pieSeries;
            CartesianSeries = cartesianSeries;
        }
    }
}