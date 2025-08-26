using StudentInfoSystem.Core.Interfaces;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentInfoSystem.Core.MockImplementations
{
    /// <summary>
    /// 文件存储库的Mock实现（模拟文件操作）
    /// 把学生的一级缓存存储在文件中
    /// </summary>
    public class MockRepository : IRepository
    {
        private readonly Dictionary<string, object> _inMemoryFiles = new();

        // 把学生接口的一级缓存存储到json文件中
        public void Save<T>(T data, string filePath)
        {
            Debug.WriteLine($"保存文件：{filePath}");
        }

        public T Load<T>(string filePath)
        {
            // 模拟文件加载
            if (_inMemoryFiles.TryGetValue(filePath, out var data))
            {
                return (T)data;
            }

            // 文件不存在时返回默认值
            return default;
        }

        public void Delete<T>(string filePath) { }
    }
}