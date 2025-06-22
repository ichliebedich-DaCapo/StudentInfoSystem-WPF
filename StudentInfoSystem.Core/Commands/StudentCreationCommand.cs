using StudentInfoSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Commands;

public class StudentCreationCommand
{
    public Student Student { get; }

    public StudentCreationCommand(Student student)
    {
        Student = student;
    }
}
