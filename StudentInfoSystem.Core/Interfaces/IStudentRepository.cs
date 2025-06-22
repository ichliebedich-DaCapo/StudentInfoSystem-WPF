using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;


public interface IStudentRepository
{
    IEnumerable<Student> GetAll();
    Student GetById(string studentId);
    void Add(Student student);
    void Update(Student student);
    void Delete(string studentId);
}
