using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentInfoSystem.Core.MockImplementations;
using System.IO;

namespace StudentInfoSystem.Tests.MockImplementations;

[TestClass]
public sealed class MockStudentServiceTests
{
    private MockStudentService _service;
    private string _testFilePath = "students.json";

    [TestInitialize]
    public void TestInitialize()
    {
        // 创建唯一测试文件
        _testFilePath = $"testdata_{Guid.NewGuid()}.json";

        // 初始化服务
        _service = new MockStudentService();
        _service.SetFilePath(_testFilePath);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // 清理测试文件
        if (File.Exists(JsonData.GetFilePath(_testFilePath)))
        {
            File.Delete(JsonData.GetFilePath(_testFilePath));
        }
    }

    [TestMethod]
    public void InitializeMockData_WhenCalled_GeneratesAtLeast100Students()
    {
        // Act
        _service.InitializeMockData();

        // Assert
        var students = _service.GetAll().ToList();

        Console.WriteLine($"已生成{students.Count}名学生");
        foreach (var student in _service.GetAll().Take(10))
        {
            Console.WriteLine($"ID: {student.Id}, 姓名: {student.Name}");
        }

        Assert.IsTrue(students.Count >= 100, "应生成至少100名学生");
        Assert.IsFalse(students.Any(s => string.IsNullOrEmpty(s.Id)), "所有学生应有有效ID");
        Assert.IsFalse(students.GroupBy(s => s.Id).Any(g => g.Count() > 1), "学生ID应唯一");
    }

    [TestMethod]
    public void LoadData_ShouldLoadStudentsFromFile()
    {
        _service.InitializeMockData();

        _service.LoadData(_testFilePath);
        var students = _service.GetAll().ToList();

        Assert.IsTrue(students.Count >= 100, "应生成至少100名学生");
        Assert.IsFalse(students.Any(s => string.IsNullOrEmpty(s.Id)), "所有学生应有有效ID");
        Assert.IsFalse(students.GroupBy(s => s.Id).Any(g => g.Count() > 1), "学生ID应唯一");
    }
}
