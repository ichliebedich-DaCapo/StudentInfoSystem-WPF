using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;

public interface IRepository
{
    /// <summary>
    /// 保存数据
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="data"></param>
    /// <param name="filePath"></param>
    void Save<T>(T data, string filePath);

    /// <summary>
    /// 加载数据到缓存（作为一级缓存）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="filePath"></param>
    /// <returns></returns>
    T Load<T>(string filePath);

    /// <summary>
    /// 删除数据
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="filePath"></param>
    void Delete<T>(string filePath);

    /// TODO 应再补充一个排序接口
}
