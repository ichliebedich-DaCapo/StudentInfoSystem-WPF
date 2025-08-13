using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Interfaces;

/// <summary>
/// 查询服务接口
/// 底层持有学生数据服务，以获取数据
/// </summary>
public interface IQueryService
{
    /// <summary>
    /// 查询（第二级缓存上，是从一级缓存数据中查询）
    /// </summary>
    /// <param name="criteria"></param>
    /// <returns></returns>
    IEnumerable<Student> Search(SearchCriteria criteria);

    /// <summary>
    /// 排序（第二级缓存下，是从二级缓存上排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    IEnumerable<Student> Sort(SortOption sortOption);
}