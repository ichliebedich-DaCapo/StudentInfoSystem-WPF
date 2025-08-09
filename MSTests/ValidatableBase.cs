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
    /// <summary>
    /// 验证对象是否完整有效
    /// </summary>
    /// <param name="results">输出验证结果列表</param>
    /// <returns>是否验证通过</returns>
    public bool Validate(out ICollection<ValidationResult> results)
    {
        // 创建验证上下文（包含要验证的对象）
        var context = new ValidationContext(this);

        // 初始化结果集合（调用方不需要提前创建）
        results = [];

        // 执行验证：检查对象所有数据注解
        return Validator.TryValidateObject(this, context, results, true);
    }
}