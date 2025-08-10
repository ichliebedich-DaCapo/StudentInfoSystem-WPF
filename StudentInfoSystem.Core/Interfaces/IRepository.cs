using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;

public interface IRepository
{
    void Save<T>(T data, string filePath);
    T Load<T>(string filePath);
}
