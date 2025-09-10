using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.MockImplementations;

public class MockStudentService : IStudentService
{
    private readonly AppDbContext _context;
    private SearchCriteria? _currentSearchCriteria;
    private SortOption? _currentSortOption;
    private bool _isSortAscending = true;
    private bool _disposed = false;

    public MockStudentService(AppDbContext context)
    {
        _context = context;
        _context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _context.ChangeTracker.AutoDetectChangesEnabled = false;

        // 异步确保数据库创建并初始化数据
        InitializeDatabaseAsync().Wait(); // 注意：在构造函数中等待异步方法
    }

    private async Task InitializeDatabaseAsync()
    {
        // 确保数据库创建
        await _context.Database.EnsureCreatedAsync();

        // 检查是否存在数据
        if (!_context.Students.Any())
        {
            // 生成100个随机学生数据
            var students = StudentDataGenerator.GenerateRandomStudents(100);
            await _context.Students.AddRangeAsync(students);
            await _context.SaveChangesAsync();
        }
    }
    public List<Student> GetAll()
    {
        return ExecuteWithPerformanceMonitoring(() =>
            _context.Students.AsNoTracking().ToList());
    }

    public Student? GetById(string studentId)
    {
        return ExecuteWithPerformanceMonitoring(() =>
            _context.Students
                .AsNoTracking()
                .FirstOrDefault(s => s.Id == studentId));
    }

    public void Add(Student student)
    {
        ExecuteWithConcurrencyControl(() =>
        {
            if (_context.Students.Any(s => s.Id == student.Id))
                throw new InvalidOperationException("学号已存在");

            _context.Students.Add(student);
            SaveStudents();
        });
    }

    public void Update(Student student)
    {
        ExecuteWithConcurrencyControl(() =>
        {
            var existing = _context.Students
                .AsTracking()
                .FirstOrDefault(s => s.Id == student.Id);

            if (existing == null)
                throw new KeyNotFoundException("学生不存在");

            _context.Entry(existing).CurrentValues.SetValues(student);
            SaveStudents();
        });
    }

    public void Delete(string studentId)
    {
        ExecuteWithConcurrencyControl(() =>
        {
            var student = _context.Students
                .AsTracking()
                .FirstOrDefault(s => s.Id == studentId);

            if (student != null)
            {
                _context.Students.Remove(student);
                SaveStudents();
            }
        });
    }

    public void Search(SearchCriteria criteria)
    {
        _currentSearchCriteria = criteria;
    }

    public void Sort(SortOption sortOption, bool isAscending)
    {
        _currentSortOption = sortOption;
        _isSortAscending = isAscending;
    }

    public IEnumerable<Student> GetAllFiltered()
    {
        return ExecuteWithPerformanceMonitoring(() =>
        {
            var query = _context.Students.AsNoTracking().AsQueryable();

            // 应用搜索条件
            if (_currentSearchCriteria?.Field != null &&
                !string.IsNullOrEmpty(_currentSearchCriteria.Keyword))
            {
                query = _currentSearchCriteria.Field switch
                {
                    SearchField.StudentId => query.Where(s => s.Id.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.Name => query.Where(s => s.Name.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.College => query.Where(s => s.College.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.Department => query.Where(s => s.Department.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.Class => query.Where(s => s.Class.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.Dormitory => query.Where(s => s.Dormitory.Contains(_currentSearchCriteria.Keyword)),
                    SearchField.Hometown => query.Where(s => s.Hometown.Contains(_currentSearchCriteria.Keyword)),
                    _ => query
                };
            }

            // 应用排序条件
            if (_currentSortOption != null)
            {
                query = (_currentSortOption, _isSortAscending) switch
                {
                    (SortOption.ByStudentId, true) => query.OrderBy(s => s.Id),
                    (SortOption.ByStudentId, false) => query.OrderByDescending(s => s.Id),
                    (SortOption.ByCollege, true) => query.OrderBy(s => s.College),
                    (SortOption.ByCollege, false) => query.OrderByDescending(s => s.College),
                    (SortOption.ByDormitory, true) => query.OrderBy(s => s.Dormitory),
                    (SortOption.ByDormitory, false) => query.OrderByDescending(s => s.Dormitory),
                    (SortOption.ByDepartment, true) => query.OrderBy(s => s.Department),
                    (SortOption.ByDepartment, false) => query.OrderByDescending(s => s.Department),
                    (SortOption.ByClass, true) => query.OrderBy(s => s.Class),
                    (SortOption.ByClass, false) => query.OrderByDescending(s => s.Class),
                    _ => query
                };
            }

            return query.ToList();
        });
    }

    public void SaveStudents()
    {
        ExecuteWithConcurrencyControl(() =>
        {
            _context.ChangeTracker.DetectChanges();
            _context.SaveChanges();
        });
    }

    public void LoadStudents(string filePath)
    {
        // 占位实现 - 实际项目中应添加文件导入逻辑
        throw new NotImplementedException("数据库加载功能需实现文件导入");
    }

    public void DeleteStudents(string filePath)
    {
        ExecuteWithConcurrencyControl(() =>
        {
            _context.Students.ExecuteDelete();
            _context.SaveChanges();
        });
    }

    #region 线程安全与性能优化
    private T ExecuteWithPerformanceMonitoring<T>(Func<T> operation)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            return operation();
        }
        finally
        {
            watch.Stop();
            // 实际项目中可添加性能日志记录
            // Debug.WriteLine($"操作耗时: {watch.ElapsedMilliseconds}ms");
        }
    }

    private void ExecuteWithConcurrencyControl(Action operation)
    {
        lock (_context)
        {
            operation();
        }
    }
    #endregion
}