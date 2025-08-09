using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 在测试项目中
namespace StudentInfoSystem.Tests;

public static class ModelValidator
{
    public static bool Validate(object model, out ICollection<ValidationResult> results)
    {
        var context = new ValidationContext(model);
        results = [];
        return Validator.TryValidateObject(model, context, results, true);
    }

    public static ICollection<ValidationResult> Validate(object model)
    {
        Validate(model, out var results);
        return results;
    }
}