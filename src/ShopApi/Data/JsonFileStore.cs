using System.Text.Json;
using System.Text.Json.Serialization;
using ShopApi.Models;

namespace ShopApi.Data;

/// Lưu toàn bộ dữ liệu vào một file JSON: đọc cả file, sửa, ghi lại cả file.
public class JsonFileStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _path;
    private readonly object _lock = new();

    public JsonFileStore(string path) => _path = path;

    public bool Exists => File.Exists(_path);

    public ShopData Load()
    {
        lock (_lock)
        {
            if (!File.Exists(_path)) return new ShopData();
            return JsonSerializer.Deserialize<ShopData>(File.ReadAllText(_path), Options) ?? new ShopData();
        }
    }

    public void Save(ShopData data)
    {
        lock (_lock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            File.WriteAllText(_path, JsonSerializer.Serialize(data, Options));
        }
    }
}
