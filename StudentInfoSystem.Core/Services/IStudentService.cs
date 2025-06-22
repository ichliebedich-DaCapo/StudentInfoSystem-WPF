using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Services;

public interface IStudentService
{
    OperationResult AddStudent(Student student);
    OperationResult UpdateStudent(Student student);
    OperationResult DeleteStudent(string studentId);
}
