
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Models;


// 用于搜索匹配的字段
public class SearchCriteria
{
    // 搜索关键字
    public string? Keyword { get; set; }

    // 搜索字段
    public SearchField? Field { get; set; }
}