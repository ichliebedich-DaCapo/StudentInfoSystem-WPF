using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StudentInfoSystem.Core.MockImplementations;

/// <summary>
/// 模拟学生服务
/// 需要搭建一个基于SQLite和EF Core的高性能学生服务
/// </summary>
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

}