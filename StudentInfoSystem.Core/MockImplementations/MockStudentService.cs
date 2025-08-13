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
/// </summary>
public class MockStudentService : IStudentService, IMockable
{
    private const string DataFileName = "students.json";
    private const int MinStudentCount = 100;

    private List<Student> _students = [];// 作为一级缓存
    private List<Student> _secondaryCache = [];// 作为二级缓存
    private List<Student> _tertiaryCache = [];// 作为三级缓存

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
        _tertiaryCache = [.. _students];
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
        return _students[0];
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
    /// 排序（三级缓存，是从二级缓存中排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    public void Sort(SortOption sortOption)
    {
        
    }


    /// <summary>
    /// 获取过滤后的所有学生信息，呈现的就是筛选后的数据，即三级缓存
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Student> GetAllFiltered()
    {
        return _tertiaryCache;
    }


}