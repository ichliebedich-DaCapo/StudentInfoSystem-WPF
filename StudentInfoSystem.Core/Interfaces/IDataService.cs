using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoSystem.Core.Interfaces;

public interface IDataService
{
    void SaveData<T>(T data, string filePath);
    T LoadData<T>(string filePath);
}
