using StudentInfoSystem.Core.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentInfoSystem.Core.MockImplementations
{
    /// <summary>
    /// 文件存储库的Mock实现（模拟文件操作）
    /// </summary>
    public class MockRepository : IRepository
    {
        private readonly Dictionary<string, object> _inMemoryFiles = new();

        public void Save<T>(T data, string filePath)
        {
            // 模拟文件保存 - 实际存储在内存字典中
            _inMemoryFiles[filePath] = data;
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