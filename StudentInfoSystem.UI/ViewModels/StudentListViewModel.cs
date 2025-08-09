using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
//using StudentInfoSystem.Core.Services;
using StudentInfoSystem.Core.Utils;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

using ToolkitObservableObject = CommunityToolkit.Mvvm.ComponentModel.ObservableObject;
//using ToolkitObservableObject = StudentInfoSystem.Core.Models.ObservableObject;

namespace StudentInfoSystem.UI.ViewModels
{
    public partial class StudentListViewModel : ToolkitObservableObject
    {
        private readonly IStudentService _studentService;

        [ObservableProperty]
        private ObservableCollection<Student> _students = new();

        [ObservableProperty]
        private Student? _selectedStudent;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditStudentCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteStudentCommand))]
        private string _searchText = string.Empty;

        public StudentListViewModel(IStudentService studentService)
        {
            _studentService = studentService;
            LoadStudents();
        }

        [RelayCommand]
        private void AddStudent()
        {
            // 实现中添加学生逻辑
        }

        [RelayCommand(CanExecute = nameof(CanEditDeleteStudent))]
        private void EditStudent()
        {
            if (SelectedStudent != null)
            {
                // 实现编辑学生逻辑
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditDeleteStudent))]
        private void DeleteStudent()
        {
            if (SelectedStudent != null)
            {
                //var result = _studentService.DeleteStudent(SelectedStudent.Id);
                //if (result.IsSuccess)
                //{
                //    Students.Remove(SelectedStudent);
                //}
            }
        }

        private bool CanEditDeleteStudent() => SelectedStudent != null;

        [RelayCommand]
        private void Search() => LoadStudents();

        private void LoadStudents()
        {
            // 模拟数据
            Students = new ObservableCollection<Student>
            {
                new Student
                {
                    Id = "2023001",
                    Name = "张三",
                    Gender = Gender.Male,
                    College = "计算机学院",
                    Department = "软件工程",
                    Class = "软件1班"
                },
                new Student
                {
                    Id = "2023002",
                    Name = "李四",
                    Gender = Gender.Female,
                    College = "文学院",
                    Department = "中文系",
                    Class = "中文2班"
                }
            };
        }
    }
}