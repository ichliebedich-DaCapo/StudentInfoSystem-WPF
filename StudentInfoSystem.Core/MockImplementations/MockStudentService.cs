using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentInfoSystem.Core.MockImplementations;



/// <summary>
/// 学生服务接口的Mock实现，使用内存列表模拟数据存储
/// 数据链路是：加载（原始数据） → 增删改（一级缓存，可修改） → 查询（二级缓存） → 排序（二级缓存）→ View和ViewModel获取数据
/// 上述分为四个步骤，执行前一个操作，后面的步骤会自动执行，确保数据准确无误。View和ViewModel获取最终的数据，用于呈现。
/// 之所以把查询和排序放在同一级缓存里，是因为查询只是筛选数据，而排序只是对数据进行整理，并没有很大的改动。况且每次查询必然触发排序，那么没必要再添加一级缓存。
/// </summary>
public class MockStudentService : IStudentService, IMockable
{
    private string DataFileName = "students.json";// 后面要恢复为const
    private const int MinStudentCount = 100;

    private List<Student> _students = [];// 作为一级缓存
    private List<Student> _secondaryCache = [];// 作为二级缓存

    // 仅仅是为了测试用
    public void SetFilePath(string filePath)
    {
        DataFileName = filePath;
    }

    /// <summary>
    /// 初始化模拟数据
    /// </summary>
    public void InitializeMockData()
    {
        // 尝试从文件加载数据
        LoadData(DataFileName);

        // 如果数据为空或少于100个，生成随机数据
        if (_students == null || _students.Count < MinStudentCount)
        {
            // 生成100个随机学生数据
            _students = StudentDataGenerator.GenerateRandomStudents(MinStudentCount);

            // 保存生成的数据
            JsonData.Save(_students, DataFileName);
        }
    }

    /// <summary>
    /// 加载数据，调用IRepository加载接口时，更新一级缓存
    /// </summary>
    public void LoadData(string filePath)
    {
        // 使用JsonData工具类加载数据
        _students = JsonData.Load<List<Student>>(filePath);

        // 如果加载失败，初始化空列表
        _students ??= [];

        // 初始化缓存
        ResetCaches();
    }

    /// <summary>
    /// 重置缓存
    /// </summary>
    private void ResetCaches()
    {
        _secondaryCache = [.. _students];
    }

    /// <summary>
    /// 获取所有学生信息（作为一级缓存），
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Student> GetAll()
    {
        return _students.AsReadOnly();
    }


    public Student GetById(string studentId)
    {
        // 在一级缓存中查找匹配的学生
        return _students.FirstOrDefault(s => s.Id == studentId);
    }

    /// <summary>
    /// 添加学生信息
    /// </summary>
    public void Add(Student student)
    {

    }

    /// <summary>
    /// 更新学生信息
    /// </summary>
    public void Update(Student student)
    {

    }
    /// <summary>
    /// 删除学生信息
    /// </summary>
    /// <param name="studentId"></param>
    public void Delete(string studentId)
    {

    }


    /// <summary>
    /// 查询（二级缓存，是从一级缓存数据中查询）
    /// </summary>
    /// <param name="criteria"></param>
    /// <returns></returns>
    public void Search(SearchCriteria criteria)
    {
      
    }

    /// <summary>
    /// 排序（二级缓存，是从二级缓存中排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    public void Sort(SortOption sortOption)
    {
        
    }


    /// <summary>
    /// 获取过滤后的所有学生信息，呈现的就是筛选后的数据，即二级缓存
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Student> GetAllFiltered()
    {
        return _secondaryCache;
    }


}