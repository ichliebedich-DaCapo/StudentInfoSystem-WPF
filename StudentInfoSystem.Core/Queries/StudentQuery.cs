using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Queries;

public class StudentQuery
{
    public string SearchTerm { get; set; }
    public string College { get; set; }
    public string Department { get; set; }
    public string SortBy { get; set; }
}
