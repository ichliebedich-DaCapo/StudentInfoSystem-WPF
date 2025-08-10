using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Models.Enums;

/// <summary>
/// 性别枚举
/// </summary>
public enum Gender:byte
{
    /// <summary>未指定</summary>
    Unknown = 0,

    /// <summary>男性</summary>
    Male = 1,

    /// <summary>女性</summary>
    Female = 2
}