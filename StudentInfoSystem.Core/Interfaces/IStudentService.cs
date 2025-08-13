using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;


public interface IStudentService
{
    /// <summary>
    /// 获取所有学生信息（第一级缓存，是从Load函数加载过来的）
    /// </summary>
    /// <returns></returns>
    IEnumerable<Student> GetAll();
    Student GetById(string studentId);

    /// <summary>
    /// 添加学生信息
    /// </summary>
    void Add(Student student);

    /// <summary>
    /// 更新学生信息
    /// </summary>
    void Update(Student student);
    /// <summary>
    /// 删除学生信息
    /// </summary>
    /// <param name="studentId"></param>
    void Delete(string studentId);
}
