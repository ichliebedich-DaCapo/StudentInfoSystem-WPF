// StudentInfoSystem.Core/Interfaces/IStatisticsService.cs
using System.Collections.Generic;
using StudentInfoSystem.Core.Models;

namespace StudentInfoSystem.Core.Interfaces;

public interface IStatisticsService
{
    Dictionary<string, int> GetCollegeDistribution();
    Dictionary<string, int> GetDepartmentDistribution();
    Dictionary<string, int> GetClassDistribution();
    Dictionary<string, int> GetHometownDistribution();
}