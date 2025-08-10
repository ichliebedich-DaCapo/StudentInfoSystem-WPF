using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using System.Collections.Generic;
using System.Linq;

namespace StudentInfoSystem.Core.MockImplementations
{
    /// <summary>
    /// 查询服务接口的Mock实现
    /// </summary>
    public class MockQueryService : IQueryService
    {
        private readonly IStudentService _studentService;

        public MockQueryService(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IEnumerable<Student> Search(SearchCriteria criteria)
        {
            var allStudents = _studentService.GetAll();

            if (string.IsNullOrWhiteSpace(criteria.Keyword))
                return allStudents;

            return criteria.Field switch
            {
                SearchField.StudentId => allStudents.Where(s => s.Id.Contains(criteria.Keyword)),
                SearchField.Name => allStudents.Where(s => s.Name.Contains(criteria.Keyword)),
                SearchField.College => allStudents.Where(s => s.College.Contains(criteria.Keyword)),
                SearchField.Department => allStudents.Where(s => s.Department.Contains(criteria.Keyword)),
                SearchField.Class => allStudents.Where(s => s.Class.Contains(criteria.Keyword)),
                SearchField.Dormitory => allStudents.Where(s => s.Dormitory.Contains(criteria.Keyword)),
                SearchField.Hometown => allStudents.Where(s => s.Hometown.Contains(criteria.Keyword)),
                _ => allStudents.Where(s =>
                    s.Id.Contains(criteria.Keyword) ||
                    s.Name.Contains(criteria.Keyword) ||
                    s.College.Contains(criteria.Keyword) ||
                    s.Department.Contains(criteria.Keyword) ||
                    s.Class.Contains(criteria.Keyword) ||
                    s.Dormitory.Contains(criteria.Keyword) ||
                    s.Hometown.Contains(criteria.Keyword))
            };
        }

        public IEnumerable<Student> Sort(SortOption sortOption)
        {
            return sortOption switch
            {
                SortOption.ByStudentId => _studentService.GetAll().OrderBy(s => s.Id),
                SortOption.ByCollege => _studentService.GetAll().OrderBy(s => s.College),
                SortOption.ByDormitory => _studentService.GetAll().OrderBy(s => s.Dormitory),
                SortOption.ByDepartment => _studentService.GetAll().OrderBy(s => s.Department),
                SortOption.ByClass => _studentService.GetAll().OrderBy(s => s.Class),
                _ => _studentService.GetAll()
            };
        }
    }
}