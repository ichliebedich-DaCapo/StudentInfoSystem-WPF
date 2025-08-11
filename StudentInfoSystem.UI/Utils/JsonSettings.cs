using System.Text;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Diagnostics;
using System.Windows;

namespace StudentInfoSystem.UI.Utils;


public static class JsonSettings
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles, // 忽略循环引用
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    public static T Load<T>(string fileName = "settings.json") where T : new()
    {
        var filePath = GetFilePath(fileName);

        try
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<T>(json, _jsonOptions) ?? new T();
            }
        }
        catch (Exception ex)
        {
            // 在实际应用中应使用日志框架
            Console.WriteLine($"加载设置失败: {ex.Message}");
        }

        return new T();
    }

    public static async Task SaveAsync<T>(T settings, string fileName = "settings.json")
    {
        var filePath = GetFilePath(fileName);

        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await JsonSerializer.SerializeAsync(fileStream, settings, _jsonOptions);
            await fileStream.FlushAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"保存设置失败: {ex.Message}");
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    "保存设置失败",
                    "设置问题",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            });
        }
    }

    public static void Save<T>(T settings, string fileName = "settings.json")
    {
        var filePath = GetFilePath(fileName);

        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(settings, _jsonOptions);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"保存设置失败: {ex.Message}");
        }
    }

    private static string GetFilePath(string fileName)
    {
#if DEBUG
        // 获取当前程序运行目录
        string appDataPath = AppDomain.CurrentDomain.BaseDirectory;
        return Path.Combine(appDataPath, "Settings", fileName);
#else
        // 路径为 C:\Users\[用户名]\AppData\Roaming\
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(
            appDataPath,
            "Fairy",
            "StudentInfoSystem",
            "Settings",
            fileName);
#endif
    }
}