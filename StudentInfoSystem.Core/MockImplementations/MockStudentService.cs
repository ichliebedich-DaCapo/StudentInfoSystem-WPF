using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentInfoSystem.Core.MockImplementations
{
    /// <summary>
    /// 学生服务接口的Mock实现，使用内存列表模拟数据存储
    /// </summary>
    public class MockStudentService : IStudentService, IMockable
    {
        private readonly List<Student> _students = [];

        /// <summary>
        /// 初始化模拟数据
        /// </summary>
        public void InitializeMockData()
        {
            // 添加测试数据
            _students.AddRange(
            [
                new Student {
                    Id = "20230001",
                    Name = "张三",
                    Gender = Gender.Male,
                    College = "计算机学院",
                    Department = "软件工程",
                    Class = "软工1班",
                    Dormitory = "1号楼101",
                    Hometown = "北京",
                    Phone = "13800138000"
                },
                new Student {
                    Id = "20230002",
                    Name = "李四",
                    Gender = Gender.Female,
                    College = "计算机学院",
                    Department = "计算机科学与技术",
                    Class = "计科1班",
                    Dormitory = "1号楼102",
                    Hometown = "上海",
                    Phone = "13900139000"
                },
                new Student {
                    Id = "20230003",
                    Name = "王五",
                    Gender = Gender.Male,
                    College = "电子信息学院",
                    Department = "通信工程",
                    Class = "通信1班",
                    Dormitory = "2号楼201",
                    Hometown = "广州",
                    Phone = "13700137000"
                }
            ]);
        }

        public IEnumerable<Student> GetAll() => _students;
        public void LoadData(string filePath)
        {
            // 从文件中加载数据
        }

        public Student GetById(string studentId) =>
            _students.FirstOrDefault(s => s.Id == studentId);

        public void Add(Student student)
        {
            if (_students.Any(s => s.Id == student.Id))
                throw new InvalidOperationException($"学号 {student.Id} 已存在");

            _students.Add(student);
        }

        public void Update(Student student)
        {
            var existing = GetById(student.Id);
            if (existing == null)
                throw new KeyNotFoundException($"未找到学号为 {student.Id} 的学生");

            // 更新所有属性
            existing.Name = student.Name;
            existing.Gender = student.Gender;
            existing.College = student.College;
            existing.Department = student.Department;
            existing.Class = student.Class;
            existing.Dormitory = student.Dormitory;
            existing.Hometown = student.Hometown;
            existing.Phone = student.Phone;
        }

        public void Delete(string studentId)
        {
            var student = GetById(studentId);
            if (student != null)
                _students.Remove(student);
        }


    }
}