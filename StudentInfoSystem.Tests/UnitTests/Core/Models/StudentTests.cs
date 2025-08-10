using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
// 使用自定义的命名空间
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Tests.UnitTests.Core.Models
{
    [TestClass] // 使用 MSTest 的 TestClass 属性
    public class StudentTests
    {
        // 仅用于临时测试开发的API

        [TestMethod]
        public void SampleTest()
        {
            // 这个输出会显示在"测试输出"窗口中
            Console.WriteLine("开始执行测试...");

        }

        [TestMethod]
        public void AlwaysPassingTest()
        {
            Console.WriteLine("这个测试应该总是通过");
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(true);
        }



        [TestMethod]
        [DataRow("20230001", true)]    // 有效学号
        [DataRow(null, false)]         // 空值无效
        [DataRow("", false)]           // 空字符串无效
        [DataRow("2023", false)]       // 位数不足
        [DataRow("202300011", false)]  // 位数过多
        [DataRow("abcdefgh", false)]   // 非数字
        public void Id_Validation_ShouldWork(string id, bool expectedIsValid)
        {
            // Arrange
            var student = new Student { Id = id };

            // Act
            var isValid = student.Validate(out var results);

            // Assert
            isValid.Should().Be(expectedIsValid);
            if (!expectedIsValid)
            {
                results.Should().Contain(r =>
                    r.MemberNames.Contains(nameof(Student.Id)));
            }
        }

        [TestMethod]
        [DataRow("张三", true)]
        [DataRow("李四", true)]
        [DataRow("欧阳", true)]
        [DataRow("诸葛", true)]
        [DataRow("A", false)]           // 少于2个字符
        [DataRow("名字太长了吧", false)] // 超过4个字符
        public void Name_Validation_ShouldWork(string name, bool expectedIsValid)
        {
            // Arrange & Act
            var student = new Student { Name = name };
            var isValid = student.Validate(out _);

            // Assert
            isValid.Should().Be(expectedIsValid);
        }

        [TestMethod]
        public void FullStudent_ValidData_ShouldPassValidation()
        {
            // Arrange
            var student = new Student
            {
                Id = "20230001",
                Name = "张三",
                Gender = Gender.Male,
                College = "计算机学院",
                Department = "软件工程系",
                Class = "软件2023-1班",
                Dormitory = "学苑5-201",
                Hometown = "浙江杭州",
                Phone = "13800138000"
            };

            // Act
            var isValid = student.Validate(out var results);

            // Assert
            isValid.Should().BeTrue();
            results.Should().BeEmpty();
        }

        [TestMethod]
        public void ObservableObject_ShouldNotifyPropertyChanged()
        {
            // Arrange
            var student = new Student();
            var changedProperties = new List<string>();
            student.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName!);

            // Act
            student.Name = "李四";
            student.Gender = Gender.Female;

            // Assert
            changedProperties.Should().ContainInOrder(
                nameof(Student.Name),
                nameof(Student.Gender));

            student.Name.Should().Be("李四");
            student.Gender.Should().Be(Gender.Female);
        }

        [TestMethod]
        public void Validate_InvalidStudent_ShouldReturnErrors()
        {
            // Arrange
            var invalidStudent = new Student
            {
                Id = "abc",
                Name = "",
                Gender = Gender.Unknown,
            };

            // Act
            var isValid = invalidStudent.Validate(out var results);

            // Assert
            isValid.Should().BeFalse();
            results.Should().HaveCount(3);

            var errorMessages = results.Select(r => r.ErrorMessage).ToList();
            errorMessages.Should().Contain("学号必须由8位数字组成");
            errorMessages.Should().Contain("姓名不能为空");
            errorMessages.Should().Contain("必须选择性别");
        }
    }
}