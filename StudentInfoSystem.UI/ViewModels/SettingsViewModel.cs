using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Utils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace StudentInfoSystem.UI.ViewModels
{
    public partial class SettingsViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        private readonly AppSettings _settings;
        private readonly IStudentService _studentService;

        [ObservableProperty]
        private bool _isSideMenuButtonEffectEnabled;

        [ObservableProperty]
        private bool _isBackgroundImageEnabled;

        [ObservableProperty]
        private string _backgroundImagePath;

        [ObservableProperty]
        private bool _autoSaveEnabled;

        [ObservableProperty]
        private int _saveInterval;

        partial void OnIsSideMenuButtonEffectEnabledChanged(bool value)
        {
            _settings.ButtonEffectVisibility = value ? Visibility.Visible : Visibility.Collapsed;
        }

        partial void OnIsBackgroundImageEnabledChanged(bool value)
        {
            _settings.IsBackgroundImageEnabled = value;
        }

        partial void OnBackgroundImagePathChanged(string value)
        {
            _settings.BackgroundImagePath = value;
        }

        partial void OnAutoSaveEnabledChanged(bool value)
        {
            _settings.AutoSaveEnabled = value;
        }

        partial void OnSaveIntervalChanged(int value)
        {
            _settings.SaveInterval = value;
        }

        public SettingsViewModel(AppSettings settings)
        {
            _settings = settings;
            _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();

            // 初始化设置值
            IsSideMenuButtonEffectEnabled = _settings.ButtonEffectVisibility == Visibility.Visible;
            IsBackgroundImageEnabled = _settings.IsBackgroundImageEnabled;
            BackgroundImagePath = _settings.BackgroundImagePath;
            AutoSaveEnabled = _settings.AutoSaveEnabled;
            SaveInterval = _settings.SaveInterval;
        }

        [RelayCommand]
        private void ResetSettings()
        {
            var result = MessageBox.Show("确定要重置所有设置为默认值吗？此操作不可撤销。",
                "确认重置", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // 重置为默认值
                _settings.ButtonEffectVisibility = Visibility.Visible;
                _settings.IsBackgroundImageEnabled = true;
                _settings.BackgroundImagePath = "";
                _settings.AutoSaveEnabled = true;
                _settings.SaveInterval = 15;

                // 更新视图模型属性
                IsSideMenuButtonEffectEnabled = true;
                IsBackgroundImageEnabled = true;
                BackgroundImagePath = "";
                AutoSaveEnabled = true;
                SaveInterval = 15;

                MessageBox.Show("设置已重置为默认值", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        [RelayCommand]
        private async Task ExportData()
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV文件 (*.csv)|*.csv|JSON文件 (*.json)|*.json",
                Title = "导出数据",
                FileName = $"学生数据_{System.DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var students = await Task.Run(() => _studentService.GetAll());

                    if (saveDialog.FilterIndex == 1) // CSV格式
                    {
                        await ExportToCsv(students, saveDialog.FileName);
                    }
                    else // JSON格式
                    {
                        await ExportToJson(students, saveDialog.FileName);
                    }

                    MessageBox.Show($"数据已成功导出到: {saveDialog.FileName}", "导出成功",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"导出数据时出错: {ex.Message}", "错误",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private async Task ImportData()
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "CSV文件 (*.csv)|*.csv|JSON文件 (*.json)|*.json",
                Title = "导入数据"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var result = MessageBox.Show("导入数据将覆盖当前所有学生数据，确定要继续吗？",
                        "警告", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                    if (result != MessageBoxResult.Yes) return;

                    List<Student> students;

                    if (openDialog.FilterIndex == 1) // CSV格式
                    {
                        students = await ImportFromCsv(openDialog.FileName);
                    }
                    else // JSON格式
                    {
                        students = await ImportFromJson(openDialog.FileName);
                    }

                    // 清空当前数据
                    await Task.Run(() => _studentService.DeleteStudents(_settings.SavedDataBasePath));

                    // 导入新数据
                    foreach (var student in students)
                    {
                        await Task.Run(() => _studentService.Add(student));
                    }

                    MessageBox.Show($"已成功导入 {students.Count} 条学生记录", "导入成功",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"导入数据时出错: {ex.Message}", "错误",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task ExportToCsv(IEnumerable<Student> students, string filePath)
        {
            var csv = new StringBuilder();
            // 添加CSV表头
            csv.AppendLine("学号,姓名,学院,系,班级,宿舍,籍贯地,电话");

            foreach (var student in students)
            {
                csv.AppendLine($"\"{student.Id}\",\"{student.Name}\",\"{student.College}\"," +
                              $"\"{student.Department}\",\"{student.Class}\",\"{student.Dormitory}\"," +
                              $"\"{student.Hometown}\","+ $"\"{student.Phone}\"");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        private async Task ExportToJson(IEnumerable<Student> students, string filePath)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(students, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        }

        private async Task<List<Student>> ImportFromCsv(string filePath)
        {
            var students = new List<Student>();
            var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);

            // 跳过表头
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                // 简单的CSV解析（处理带引号的字段）
                var fields = ParseCsvLine(line);
                if (fields.Length >= 7) // 确保有足够的字段
                {
                    students.Add(new Student
                    {
                        Id = fields[0].Trim('"'),
                        Name = fields[1].Trim('"'),
                        College = fields[2].Trim('"'),
                        Department = fields[3].Trim('"'),
                        Class = fields[4].Trim('"'),
                        Dormitory = fields[5].Trim('"'),
                        Hometown = fields[6].Trim('"')
                    });
                }
            }

            return students;
        }

        private async Task<List<Student>> ImportFromJson(string filePath)
        {
            var json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            return System.Text.Json.JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var inQuotes = false;
            var currentField = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            result.Add(currentField.ToString());
            return result.ToArray();
        }
    }
}