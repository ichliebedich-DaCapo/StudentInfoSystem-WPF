
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Models;


// ÓÃÓÚËÑË÷Æ¥ÅäµÄ×Ö¶Î
public class SearchCriteria
{
    public string? Keyword { get; set; }
    public SearchField? Field { get; set; }
}