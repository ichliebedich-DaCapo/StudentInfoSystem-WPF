using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Interfaces;

public interface IQueryService
{
    /// <summary>
    /// 查询（第二级缓存，是从一级缓存数据中查询）
    /// </summary>
    /// <param name="criteria"></param>
    /// <returns></returns>
    IEnumerable<Student> Search(IEnumerable<Student> students,SearchCriteria criteria);

    /// <summary>
    /// 排序（第二级缓存，是从一级缓存数据中排序）
    /// </summary>
    /// <param name="sortOption"></param>
    /// <returns></returns>
    IEnumerable<Student> Sort(IEnumerable<Student> students, SortOption sortOption);
}