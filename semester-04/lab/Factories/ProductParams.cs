namespace ElectronicsStore.Factories;

public class ProductParams
{
    private readonly Dictionary<string, object> _data = new();

    public void Set(string key, object value) => _data[key] = value;

    public T Get<T>(string key) => (T)Convert.ChangeType(_data[key], typeof(T));

    public T TryGet<T>(string key, T fallback) =>
        _data.TryGetValue(key, out var raw)
            ? (T)Convert.ChangeType(raw, typeof(T))
            : fallback;
}
