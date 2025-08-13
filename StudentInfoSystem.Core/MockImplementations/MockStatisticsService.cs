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
            return null;
        }

        public Dictionary<string, int> GetDepartmentDistribution()
        {
            return null;
        }

        public Dictionary<string, int> GetClassDistribution()
        {
            return null;
        }

        public Dictionary<string, int> GetHometownDistribution()
        {
            return null;
        }
    }
}