using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentInfoSystem.Core.MockImplementations
{
    /// <summary>
    /// 统计服务接口的Mock实现
    /// </summary>
    public class MockStatisticsService : IStatisticsService
    {
        private readonly IStudentService _studentService;

        public MockStatisticsService(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public Dictionary<string, int> GetCollegeDistribution()
        {
            return _studentService.GetAll()
                .GroupBy(s => s.College)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetDepartmentDistribution()
        {
            return _studentService.GetAll()
                .GroupBy(s => s.Department)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetClassDistribution()
        {
            return _studentService.GetAll()
                .GroupBy(s => s.Class)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetHometownDistribution()
        {
            return _studentService.GetAll()
                .GroupBy(s => s.Hometown)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}