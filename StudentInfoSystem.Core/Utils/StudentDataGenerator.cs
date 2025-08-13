using System;
using System.Collections.Generic;
using System.Linq;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;

namespace StudentInfoSystem.Core.Utils;

public static class StudentDataGenerator
{
    private static readonly Random _random = new Random();

    // 姓氏列表
    private static readonly string[] _lastNames =
    {
        "李", "王", "张", "刘", "陈", "杨", "赵", "黄", "周", "吴",
        "徐", "孙", "胡", "朱", "高", "林", "何", "郭", "马", "罗"
    };

    // 名字列表
    private static readonly string[] _firstNames =
    {
        "伟", "芳", "娜", "秀英", "敏", "静", "丽", "强", "磊", "军",
        "洋", "勇", "艳", "杰", "娟", "涛", "明", "超", "秀兰", "霞"
    };

    // 学院列表
    private static readonly string[] _colleges =
    {
        "计算机学院", "电子信息学院", "机械工程学院", "材料科学与工程学院",
        "土木工程学院", "化学化工学院", "生命科学学院", "医学院",
        "经济管理学院", "人文学院", "法学院", "艺术学院"
    };

    // 部门列表（按学院分组）
    private static readonly Dictionary<string, string[]> _departments = new()
    {
        ["计算机学院"] = new[] { "计算机科学与技术", "软件工程", "网络工程", "人工智能" },
        ["电子信息学院"] = new[] { "电子信息工程", "通信工程", "电子科学与技术", "集成电路" },
        ["机械工程学院"] = new[] { "机械工程", "车辆工程", "工业设计", "智能制造" },
        ["材料科学与工程学院"] = new[] { "材料科学与工程", "高分子材料", "纳米材料" },
        ["土木工程学院"] = new[] { "土木工程", "建筑环境与能源应用工程", "工程管理" },
        ["化学化工学院"] = new[] { "化学工程与工艺", "应用化学", "制药工程" },
        ["生命科学学院"] = new[] { "生物技术", "生物工程", "食品科学与工程" },
        ["医学院"] = new[] { "临床医学", "口腔医学", "护理学", "药学" },
        ["经济管理学院"] = new[] { "经济学", "金融学", "会计学", "工商管理" },
        ["人文学院"] = new[] { "汉语言文学", "历史学", "哲学", "新闻学" },
        ["法学院"] = new[] { "法学", "知识产权" },
        ["艺术学院"] = new[] { "音乐学", "美术学", "设计学", "舞蹈学" }
    };

    // 班级后缀
    private static readonly string[] _classSuffixes = { "1班", "2班", "3班", "4班", "5班" };

    // 宿舍楼
    private static readonly string[] _dormitories = { "1号楼", "2号楼", "3号楼", "4号楼", "5号楼" };

    // 宿舍房间号
    private static readonly string[] _rooms = { "101", "102", "201", "202", "301", "302", "401", "402" };

    // 籍贯省份
    private static readonly string[] _provinces =
    {
        "北京", "上海", "天津", "重庆", "河北", "山西", "辽宁", "吉林", "黑龙江",
        "江苏", "浙江", "安徽", "福建", "江西", "山东", "河南", "湖北", "湖南",
        "广东", "海南", "四川", "贵州", "云南", "陕西", "甘肃", "青海", "台湾",
        "内蒙古", "广西", "西藏", "宁夏", "新疆", "香港", "澳门"
    };

    // 城市后缀
    private static readonly string[] _citySuffixes = { "市", "区", "县" };

    // 电话号码前缀
    private static readonly string[] _phonePrefixes = { "130", "131", "132", "133", "134", "135", "136", "137", "138", "139" };

    /// <summary>
    /// 生成随机学生数据
    /// </summary>
    /// <param name="count">生成数量</param>
    /// <returns>随机学生列表</returns>
    public static List<Student> GenerateRandomStudents(int count)
    {
        var students = new List<Student>();
        var usedIds = new HashSet<string>();

        for (int i = 0; i < count; i++)
        {
            var student = new Student
            {
                Id = GenerateUniqueId(usedIds),
                Name = GenerateRandomName(),
                Gender = GenerateRandomGender(),
                College = GenerateRandomCollege(),
                Department = GenerateRandomDepartment(),
                Class = GenerateRandomClass(),
                Dormitory = GenerateRandomDormitory(),
                Hometown = GenerateRandomHometown(),
                Phone = GenerateRandomPhone()
            };

            students.Add(student);
        }

        return students;
    }

    private static string GenerateUniqueId(HashSet<string> usedIds)
    {
        string id;
        do
        {
            id = $"{_random.Next(2020, 2025)}{_random.Next(1000, 9999)}";
        } while (usedIds.Contains(id));

        usedIds.Add(id);
        return id;
    }

    private static string GenerateRandomName()
    {
        var lastName = _lastNames[_random.Next(_lastNames.Length)];
        var firstName = _firstNames[_random.Next(_firstNames.Length)];
        return lastName + firstName;
    }

    private static Gender GenerateRandomGender()
    {
        return _random.Next(2) == 0 ? Gender.Male : Gender.Female;
    }

    private static string GenerateRandomCollege()
    {
        return _colleges[_random.Next(_colleges.Length)];
    }

    private static string GenerateRandomDepartment()
    {
        var college = GenerateRandomCollege();
        var departments = _departments[college];
        return departments[_random.Next(departments.Length)];
    }

    private static string GenerateRandomClass()
    {
        var year = _random.Next(1, 5);
        return $"{year}级{_classSuffixes[_random.Next(_classSuffixes.Length)]}";
    }

    private static string GenerateRandomDormitory()
    {
        var building = _dormitories[_random.Next(_dormitories.Length)];
        var room = _rooms[_random.Next(_rooms.Length)];
        return $"{building}{room}";
    }

    private static string GenerateRandomHometown()
    {
        var province = _provinces[_random.Next(_provinces.Length)];
        var city = province + _citySuffixes[_random.Next(_citySuffixes.Length)];
        return city;
    }

    private static string GenerateRandomPhone()
    {
        var prefix = _phonePrefixes[_random.Next(_phonePrefixes.Length)];
        var suffix = _random.Next(10000000, 99999999).ToString();
        return prefix + suffix;
    }
}