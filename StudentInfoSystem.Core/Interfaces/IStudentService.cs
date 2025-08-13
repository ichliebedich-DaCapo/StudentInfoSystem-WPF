using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;


/// <summary>
/// 学生信息业务接口
/// 底层调用的是IRepository接口，来实现数据的增删改
/// </summary>
public interface IStudentService
{
    /// <summary>
    /// 获取所有学生信息（作为一级缓存），
    /// </summary>
    /// <returns></returns>
    IEnumerable<Student> GetAll();

    /// <summary>
    /// 加载数据，调用IRepository加载接口时，更新一级缓存
    /// </summary>
    void LoadData(string filePath);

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
