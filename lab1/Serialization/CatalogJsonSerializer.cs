using System.Text.Encodings.Web;
using System.Text.Json;
using ElectronicsStore.Collections;
using ElectronicsStore.Models;

namespace ElectronicsStore.Serialization;

public static class CatalogJsonSerializer
{
    private static readonly JsonSerializerOptions _innerOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new ProductJsonConverter(_innerOptions) },
    };

    public static void Save(ProductCatalog catalog, string filePath)
    {
        string json = JsonSerializer.Serialize(catalog.GetAll(), Options);
        File.WriteAllText(filePath, json);
    }

    public static List<Product> Load(string filePath)
    {
        if (!File.Exists(filePath))
            return [];

        string json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        return JsonSerializer.Deserialize<List<Product>>(json, Options) ?? [];
    }
}
