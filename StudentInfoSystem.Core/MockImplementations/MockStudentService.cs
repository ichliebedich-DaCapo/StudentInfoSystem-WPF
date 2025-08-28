using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StudentInfoSystem.Core.MockImplementations;

/// <summary>
/// 学生服务接口的Mock实现，使用内存列表模拟数据存储
/// 数据链路是：加载（原始数据） → 增删改（一级缓存，可修改） → 查询（二级缓存） → 排序（二级缓存）→ View和ViewModel获取数据
/// ①上述分为四个步骤，执行前一个操作，后面的步骤会自动执行缓存也会自动刷新（需要自己实现），确保数据准确无误。View和ViewModel获取最终的数据，用于呈现。
/// ②之所以把查询和排序放在同一级缓存里，是因为查询只是筛选数据，而排序只是对数据进行整理，并没有很大的改动。况且每次查询必然触发排序，那么没必要再添加一级缓存。
/// ③分成两级缓存还有一个优势，再进行大量增删改操作后，依旧持有原始数据，那么意味着可以随时还原数据。所以每次增删改之后，都没必要保存数据，保存数据的事就给其他Service处理即可。
/// </summary>
public class MockStudentService : IStudentService
{
    private const int MinStudentCount = 100;// 用于测试的
    private readonly IRepository _repository;

    private string _dataFileName = "students.db";// 这是默认数据库文件名，后续做扩展时再把它数据持久化
    private List<Student> _students = [];// 作为一级缓存
    private List<Student> _secondaryCache = [];// 作为二级缓存

    // 仅仅是为了测试用
    public void SetFilePath(string filePath)
    {
        _dataFileName = filePath;
    }


    // 新增私有字段
    private SearchCriteria? _lastSearchCriteria;
    private SortOption? _lastSortOption;
    /// <summary>
    /// 刷新二级缓存（先执行搜索过滤，再执行排序）
    /// </summary>
    private void RefreshSecondaryCache()
    {
        // 清空旧缓存引用
        _secondaryCache?.Clear();
        _secondaryCache = null;

        // 步骤1：应用搜索过滤
        IEnumerable<Student> result = _students;
        if (_lastSearchCriteria?.Field != null && !string.IsNullOrEmpty(_lastSearchCriteria.Keyword))
        {
            result = ApplySearchFilter(result, _lastSearchCriteria);
        }

        // 步骤2：应用排序
        if (_lastSortOption != null)
        {
            result = ApplySort(result, _lastSortOption.Value);
        }

        _secondaryCache = result.ToList();
    }

    /// <summary>
    /// 根据搜索条件过滤学生集合
    /// </summary>
    /// <param name="source">原始数据源</param>
    /// <param name="criteria">搜索条件</param>
    /// <returns>过滤后的学生集合</returns>
    private IEnumerable<Student> ApplySearchFilter(IEnumerable<Student> source, SearchCriteria criteria)
    {
        return source.Where(student =>
        {
            return criteria.Field switch
            {
                SearchField.StudentId => student.Id.Contains(criteria.Keyword),
                SearchField.Name => student.Name.Contains(criteria.Keyword),
                SearchField.College => student.College.Contains(criteria.Keyword),
                SearchField.Department => student.Department.Contains(criteria.Keyword),
                SearchField.Class => student.Class.Contains(criteria.Keyword),
                SearchField.Dormitory => student.Dormitory.Contains(criteria.Keyword),
                SearchField.Hometown => student.Hometown.Contains(criteria.Keyword),
                _ => false,
            };
        });
    }
    /// <summary>
    /// 根据排序选项对学生集合排序
    /// </summary>
    /// <param name="source">原始数据源</param>
    /// <param name="option">排序选项</param>
    /// <returns>排序后的学生集合</returns>
    private IEnumerable<Student> ApplySort(IEnumerable<Student> source, SortOption option)
    {
        return option switch
        {
            SortOption.ByStudentId => source.OrderBy(s => s.Id),
            SortOption.ByCollege => source.OrderBy(s => s.College),
            SortOption.ByDormitory => source.OrderBy(s => s.Dormitory),
            SortOption.ByDepartment => source.OrderBy(s => s.Department),
            SortOption.ByClass => source.OrderBy(s => s.Class),
            _ => source
        };
    }

    

    public MockStudentService(IRepository repository)
    {
        _repository = repository;
        _students = [];
        _secondaryCache = [];

        // 现在使用数据库路径
        LoadStudents(_dataFileName); 
    }

    // 保存所有学生信息，需要知道文件路径，因为保存的只可能是当前打开的文件数据
    public void SaveStudents() {
        _repository.Save(_students, _dataFileName);
    }

    /// <summary>
    /// 加载所有学生信息
    /// 自动更新一、二级缓存，并且应自动去除搜索条件等
    /// </summary>
    /// <param name="filePath"></param>
    public void LoadStudents(string filePath) {
        // 正常情况下
        _students?.Clear();
        _secondaryCache?.Clear();
        _students = _repository.Load<List<Student>>(filePath) ?? [];
        _secondaryCache = new List<Student>(_students);
        _lastSearchCriteria = null; // 重置搜索条件
        _lastSortOption = null;     // 重置排序条件

        /// 测试情况下（不要删除注释）
        //if (!_students.Any() || _students.Count < MinStudentCount)
        //{
        //    // 生成100个随机学生数据
        //    _students = StudentDataGenerator.GenerateRandomStudents(MinStudentCount);
        //    SaveStudents();
        //}
    }

    // 删除所有学生信息，也需要知道文件路径
    public void DeleteStudents(string filePath)
    {
        _repository.Delete<List<Student>>(filePath);
    }

    // ============================ 一级缓存操作 ==============================
    /// <summary>
    /// 获取所有学生信息（作为一级缓存），
    /// </summary>
    /// <returns></returns>
    public List<Student> GetAll()
    {
        return _students;
    }


    public Student? GetById(string studentId)
    {
        // 在一级缓存中查找匹配的学生
        return _students.FirstOrDefault(s => s.Id == studentId);
    }

    /// <summary>
    /// 添加学生信息
    /// </summary>
    public void Add(Student student)
    {
        // 验证学号是否已存在
        if (_students.Any(s => s.Id == student.Id))
        {
            // 弹出一个警告提示框
            MessageBox.Show($"学号 {student.Id}已存在，请勿重复添加", "添加失败", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        _students.Add(student);
        _lastSearchCriteria = null; // 重置搜索条件
        _lastSortOption = null;     // 重置排序条件
        RefreshSecondaryCache();
    }

    /// <summary>
    /// 更新学生信息
    /// </summary>
    public void Update(Student student)
    {
        var existing = _students.FirstOrDefault(s => s.Id == student.Id) ?? throw new KeyNotFoundException($"找不到学号为 {student.Id} 的学生");

        // 更新所有属性（实际项目应使用AutoMapper等工具）
        existing.Name = student.Name;
        existing.Gender = student.Gender;
        existing.College = student.College;
        existing.Department = student.Department;
        existing.Class = student.Class;
        existing.Dormitory = student.Dormitory;
        existing.Hometown = student.Hometown;
        existing.Phone = student.Phone;

        RefreshSecondaryCache();
    }
    /// <summary>
    /// 删除学生信息
    /// </summary>
    /// <param name="studentId"></param>
    public void Delete(string studentId)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId) ?? throw new KeyNotFoundException($"找不到学号为 {studentId} 的学生");
        _students.Remove(student);
        RefreshSecondaryCache();
    }

    // ============================ 二级缓存操作 ==============================
    /// <summary>
    /// 查询（二级缓存，是从一级缓存数据中查询）
    /// </summary>
    /// <param name="criteria"></param>
    /// <returns></returns>
    public void Search(SearchCriteria criteria)
    {
        _lastSearchCriteria = criteria;
        RefreshSecondaryCache(); // 会同时应用上次的排序条件
    }

    /// <summary>
    /// 排序（二级缓存，是从二级缓存中排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    public void Sort(SortOption sortOption, bool isUp)
    {
        _lastSortOption = sortOption;
        RefreshSecondaryCache(); // 会同时应用上次的搜索条件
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