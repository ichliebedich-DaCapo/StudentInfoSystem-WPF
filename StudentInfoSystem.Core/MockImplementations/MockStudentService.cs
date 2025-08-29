using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StudentInfoSystem.Core.MockImplementations;

public class MockStudentService : IStudentService
{
    private readonly AppDbContext _context;

    public MockStudentService(AppDbContext context)
    {
        _context = context;
        // 配置EF Core高性能模式
        _context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _context.ChangeTracker.AutoDetectChangesEnabled = false;

        // 测试情况下（不要删除注释）
        //if (!_context.Students.Any())
        //{
        //    // 生成100个随机学生数据
        //    var students = StudentDataGenerator.GenerateRandomStudents(100);
        //    _context.Students.AddRange(students);
        //    SaveStudents();
        //}
    }

    // ======================== 核心方法 =========================
    public void SaveStudents() => _context.SaveChanges();

    public void LoadStudents(string filePath)
    {
        // SQLite文件路径已在DbContext配置
        // 无缓存需要清除
    }

    public void DeleteStudents(string filePath)
    {
        _context.Students.ExecuteDelete(); // 高性能批量删除
    }

    // ======================== 一级缓存操作 =========================
    public List<Student> GetAll()
    {
        // 直接查询数据库，使用AsNoTracking避免跟踪
        return _context.Students.AsNoTracking().ToList();
    }

    public Student? GetById(string studentId)
    {
        // 直接查询数据库
        return _context.Students
            .AsNoTracking()
            .FirstOrDefault(s => s.Id == studentId);
    }

    public void Add(Student student)
    {
        // 唯一性校验
        if (_context.Students.Any(s => s.Id == student.Id))
        {
            MessageBox.Show($"学号 {student.Id}已存在，请勿重复添加", "添加失败",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 重新启用变更跟踪
        _context.ChangeTracker.TrackGraph(student, e => e.Entry.State = EntityState.Added);
        _context.SaveChanges();
    }

    public void Update(Student student)
    {
        // 使用新的DbContext实例确保线程安全
        using var tempContext = new AppDbContext();

        var existing = tempContext.Students.Find(student.Id);
        if (existing == null) return;

        // 更新实体
        tempContext.Entry(existing).CurrentValues.SetValues(student);
        tempContext.SaveChanges();
    }

    public void Delete(string studentId)
    {
        // 使用新的DbContext实例确保线程安全
        using var tempContext = new AppDbContext();

        var student = tempContext.Students.Find(studentId);
        if (student == null) return;

        tempContext.Students.Remove(student);
        tempContext.SaveChanges();
    }

    // ======================== 二级缓存操作 =========================
    public void Search(SearchCriteria criteria)
    {
        // 保留搜索条件，用于后续查询
    }

    public void Sort(SortOption sortOption, bool isAscending)
    {
        // 保留排序选项，用于后续查询
    }

    public IEnumerable<Student> GetAllFiltered()
    {
        // 直接构建查询并返回结果
        return BuildFilteredQuery().ToList();
    }

    // ======================== 私有方法 =========================
    private IQueryable<Student> BuildFilteredQuery()
    {
        // 创建新的DbContext实例确保线程安全
        using var tempContext = new AppDbContext();
        IQueryable<Student> query = tempContext.Students.AsNoTracking();

        // 应用搜索条件
        // 注意：这里需要根据实际搜索条件实现
        // 以下是示例代码：
        /*
        if (!string.IsNullOrEmpty(_searchKeyword) && _searchField.HasValue)
        {
            string keyword = _searchKeyword.ToLower();
            switch (_searchField.Value)
            {
                case SearchField.StudentId:
                    query = query.Where(s => s.Id.ToLower().Contains(keyword));
                    break;
                case SearchField.Name:
                    query = query.Where(s => s.Name.ToLower().Contains(keyword));
                    break;
                // 其他字段类似
            }
        }
        */

        // 应用排序
        // 注意：这里需要根据实际排序选项实现
        // 以下是示例代码：
        /*
        if (_sortOption.HasValue)
        {
            query = _isSortAscending 
                ? ApplyAscendingSort(query, _sortOption.Value) 
                : ApplyDescendingSort(query, _sortOption.Value);
        }
        */

        return query;
    }

    private IQueryable<Student> ApplyAscendingSort(IQueryable<Student> query, SortOption option)
    {
        return option switch
        {
            SortOption.ByStudentId => query.OrderBy(s => s.Id),
            SortOption.ByCollege => query.OrderBy(s => s.College),
            SortOption.ByDormitory => query.OrderBy(s => s.Dormitory),
            SortOption.ByDepartment => query.OrderBy(s => s.Department),
            SortOption.ByClass => query.OrderBy(s => s.Class),
            _ => query
        };
    }

    private IQueryable<Student> ApplyDescendingSort(IQueryable<Student> query, SortOption option)
    {
        return option switch
        {
            SortOption.ByStudentId => query.OrderByDescending(s => s.Id),
            SortOption.ByCollege => query.OrderByDescending(s => s.College),
            SortOption.ByDormitory => query.OrderByDescending(s => s.Dormitory),
            SortOption.ByDepartment => query.OrderByDescending(s => s.Department),
            SortOption.ByClass => query.OrderByDescending(s => s.Class),
            _ => query
        };
    }
}