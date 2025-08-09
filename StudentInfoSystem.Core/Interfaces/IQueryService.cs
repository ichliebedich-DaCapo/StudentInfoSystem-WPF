using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;

public interface IQueryService
{
    IEnumerable<Student> SearchStudents(SearchCriteria criteria);
    IEnumerable<Student> SortStudents(SortOption sortOption);
}