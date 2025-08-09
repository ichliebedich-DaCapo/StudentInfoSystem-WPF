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
    IEnumerable<Student> Search(SearchCriteria criteria);
    IEnumerable<Student> Sort(SortOption sortOption);
}