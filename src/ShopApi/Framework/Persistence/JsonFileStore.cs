using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShopApi.Framework.Persistence;

/// Lưu toàn bộ dữ liệu vào một file JSON, chia thành từng phần ("Products", "Vouchers", "Orders").
/// Mỗi repository chỉ đọc / ghi đúng phần của mình; phần khác trong file được giữ nguyên.
public class JsonFileStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly JsonNodeOptions NodeOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly string _path;
    private readonly object _lock = new();

    public JsonFileStore(string path) => _path = path;

    public bool HasDataFile => File.Exists(_path);

    /// Đọc một phần của file dưới dạng danh sách; phần chưa có thì trả danh sách rỗng.
    public List<T> ReadList<T>(string section)
    {
        lock (_lock)
        {
            var node = LoadRoot()[section];
            return node is null ? new List<T>() : node.Deserialize<List<T>>(Options) ?? new List<T>();
        }
    }

    /// Ghi đè một phần của file, giữ nguyên các phần khác.
    public void WriteList<T>(string section, IEnumerable<T> items)
    {
        lock (_lock)
        {
            var root = LoadRoot();
            var list = items.ToList();
            root[section] = JsonSerializer.SerializeToNode(list, Options);

            var full_path = Path.GetFullPath(_path);
            var directory = Path.GetDirectoryName(full_path)!;
            Directory.CreateDirectory(directory);

            var json = root.ToJsonString(Options);
            File.WriteAllText(_path, json);
        }
    }

    private JsonObject LoadRoot()
    {
        if (!File.Exists(_path))
            return new JsonObject(NodeOptions);

        var json = File.ReadAllText(_path);
        return JsonNode.Parse(json, NodeOptions) as JsonObject ?? new JsonObject(NodeOptions);
    }
}
