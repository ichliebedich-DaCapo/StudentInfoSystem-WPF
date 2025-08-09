using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 在测试项目中
namespace StudentInfoSystem.Tests;

public class ValidatableBase
{
    public bool Validate(out ICollection<ValidationResult> results)
    {
        var context = new ValidationContext(this);
        results = [];
        return Validator.TryValidateObject(this, context, results, true);
    }
}