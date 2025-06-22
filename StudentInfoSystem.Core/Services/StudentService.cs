using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Utils;

namespace StudentInfoSystem.Core.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public OperationResult AddStudent(Student student)
    {
        _repository.Add(student);
        return OperationResult.Success();
    }

    public OperationResult UpdateStudent(Student student)
    {
        _repository.Update(student);
        return OperationResult.Success();
    }

    public OperationResult DeleteStudent(string studentId)
    {
        _repository.Delete(studentId);
        return OperationResult.Success();
    }
}
