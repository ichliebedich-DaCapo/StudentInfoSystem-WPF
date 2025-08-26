using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Interfaces;


/// <summary>
/// 学生信息业务接口
/// 底层调用的是IRepository接口，来实现数据的增删改查，并持有两级缓存
/// </summary>
public interface IStudentService
{
    
    /// <summary>
    /// 加载数据，底层实现调用IRepository加载接口时，更新一级缓存
    /// </summary>
    void LoadData(string filePath);

    // ============================ 一级缓存操作 ==============================

    /// <summary>
    /// 获取所有学生信息（作为一级缓存），
    /// </summary>
    /// <returns></returns>
    List<Student> GetAll();


    // 获取指定id的学生信息，可能为Null
    Student? GetById(string studentId);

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

    // ============================ 二级缓存操作 ==============================

    /// <summary>
    /// 查询（二级缓存，是从一级缓存数据中查询）
    /// </summary>
    /// <param name="criteria"></param>
    /// <returns></returns>
    void Search(SearchCriteria criteria);

    /// <summary>
    /// 排序（二级缓存，是从二级缓存中排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    void Sort(SortOption sortOption,bool isUp);


    /// <summary>
    /// 获取过滤后的所有学生信息，呈现的就是筛选后的数据，即二级缓存
    /// </summary>
    /// <returns></returns>
    IEnumerable<Student> GetAllFiltered();
}
