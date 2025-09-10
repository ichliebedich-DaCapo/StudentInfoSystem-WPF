using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.MockImplementations;

public class StudentService : IStudentService,IDisposable
{
    private AppDbContext _context;
    private SearchCriteria? _currentSearchCriteria;
    private SortOption? _currentSortOption;
    private bool _isSortAscending = true;
    private bool _disposed = false;
    private readonly AppSettings _settings;

    public StudentService(AppSettings settings)
    {
        _settings = settings;
        // 首次运行时不应创建数据库文件
        // 使用内存数据库作为临时解决方案
        _context = new AppDbContext($"Data Source={_settings.SavedDataBasePath}");
        _context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _context.ChangeTracker.AutoDetectChangesEnabled = false;
        // 创建内存数据库结构
        _context.Database.EnsureCreated();
    }
    
    public List<Student> GetAll()
    {
        // 如果使用的是内存数据库，返回空列表
        if (_context.Database.IsSqlite() && _context.Database.GetDbConnection().DataSource == ":memory:")
        {
            return new List<Student>();
        }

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
        ExecuteWithConcurrencyControl(() =>
        {
            try
            {
                // 1. 更新应用程序设置中的数据库路径
                _settings.SavedDataBasePath = filePath;


                var newContext = new AppDbContext($"Data Source={filePath}");
                newContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
                newContext.ChangeTracker.AutoDetectChangesEnabled = false;

                // 3. 确保数据库存在
                newContext.Database.EnsureCreated();

                // 4. 替换当前上下文
                _context.Dispose(); // 释放旧上下文
                _context = newContext;

                // 5. 重置搜索和排序条件
                _currentSearchCriteria = null;
                _currentSortOption = null;
                _isSortAscending = true;


            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"无法加载数据库文件: {ex.Message}");
            }
        });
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

    #region IDisposable实现
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context?.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    #endregion

}