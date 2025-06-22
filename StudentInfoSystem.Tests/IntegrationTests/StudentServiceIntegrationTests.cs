using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Tests.IntegrationTests;

// Tests/IntegrationTests/StudentServiceIntegrationTests.cs
[TestClass]
public class StudentServiceIntegrationTests
{
    private string _testFilePath;

    [TestInitialize]
    public void Setup()
    {
        _testFilePath = Path.GetTempFileName(); // 创建临时文件
    }

    // 测试文件存储集成
    [TestMethod]
    public async Task SaveAndLoadStudents_ShouldMaintainData()
    {
        // 准备测试数据
        var students = new List<Student>
        {
            new Student { Id = "ITG001", Name = "集成测试学生A" },
            new Student { Id = "ITG002", Name = "集成测试学生B" }
        };

        // 创建真实服务实例（非Mock）
        //var fileService = new JsonFileService();
        //var repository = new FileStudentRepository(fileService, _testFilePath);
        //var service = new StudentService(repository);

        //// 保存数据
        //await service.SaveAllStudents(students);

        //// 从文件重新加载
        //var loadedStudents = await service.GetAllStudents();

        //// 验证数据一致性
        //loadedStudents.Should().HaveCount(2);
        //loadedStudents.Should().Contain(s => s.Name == "集成测试学生B");
    }

    // 测试删除操作
    [TestMethod]
    public async Task DeleteStudent_ShouldSyncToFile()
    {
        // ...初始化数据...

        //// 删除操作
        //await service.DeleteStudent("ITG001");

        //// 重新加载验证
        //var remaining = await service.GetAllStudents();
        //remaining.Should().HaveCount(1);
        //File.ReadAllText(_testFilePath).Should().NotContain("ITG001");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_testFilePath))
            File.Delete(_testFilePath);
    }
}
