using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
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
        private List<Student> _students = [];// 作为一级缓存
        private List<Student> _secondaryCache = [];// 作为二级缓存
        private List<Student> _tertiaryCache = [];// 作为三级缓存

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

        /// <summary>
        /// 加载数据，调用IRepository加载接口时，更新一级缓存
        /// </summary>
        public void LoadData(string filePath)
        {

        }

        /// <summary>
        /// 获取所有学生信息（作为一级缓存），
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Student> GetAll()
        {
            return _students;
        }


        public Student GetById(string studentId)
        {
            return _students[0];
        }

        /// <summary>
        /// 添加学生信息
        /// </summary>
        public void Add(Student student)
        {

        }

        /// <summary>
        /// 更新学生信息
        /// </summary>
        public void Update(Student student)
        {

        }
        /// <summary>
        /// 删除学生信息
        /// </summary>
        /// <param name="studentId"></param>
        public void Delete(string studentId)
        {

        }


        /// <summary>
        /// 查询（二级缓存，是从一级缓存数据中查询）
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public void Search(SearchCriteria criteria)
        {
          
        }

        /// <summary>
        /// 排序（三级缓存，是从二级缓存中排序）
        /// </summary>
        /// <param name="sortOption"></param>
        /// <returns></returns>
        public void Sort(SortOption sortOption)
        {
            
        }


        /// <summary>
        /// 获取过滤后的所有学生信息，呈现的就是筛选后的数据，即三级缓存
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Student> GetAllFiltered()
        {
            return _tertiaryCache;
        }


    }
}