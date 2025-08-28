using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentInfoSystem.Core.MockImplementations
{
    public class MockRepository : IRepository
    {
        private readonly AppDbContext _context;

        public MockRepository()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated(); // 确保数据库创建
        }

        public void Save<T>(T data, string filePath)
        {
            if (typeof(T) == typeof(List<Student>))
            {
                var students = data as List<Student>;
                if (students == null) return;

                // 清空现有数据
                _context.Students.RemoveRange(_context.Students);
                _context.SaveChanges();

                // 添加新数据
                _context.Students.AddRange(students);
                _context.SaveChanges();
            }
        }

        public T Load<T>(string filePath)
        {
            if (typeof(T) == typeof(List<Student>))
            {
                return (T)(object)_context.Students.ToList();
            }
            return default;
        }

        public void Delete<T>(string filePath)
        {
            if (typeof(T) == typeof(List<Student>))
            {
                _context.Students.RemoveRange(_context.Students);
                _context.SaveChanges();
            }
        }
    }
}