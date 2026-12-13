using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;
using ElectronicsStore.Models;

namespace ElectronicsStore.Serialization;

public class ProductJsonConverter(JsonSerializerOptions innerOptions) : JsonConverter<Product>
{
    public override Product? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        if (!doc.RootElement.TryGetProperty("type", out var typeProp))
            throw new JsonException("Отсутствует дискриминатор 'type' в JSON.");

        string typeName = typeProp.GetString()!;
        Type concreteType = FindConcreteType(typeName)
            ?? throw new JsonException($"Неизвестный тип продукта: '{typeName}'.");

        return (Product?)JsonSerializer.Deserialize(doc.RootElement.GetRawText(), concreteType, innerOptions);
    }

    public override void Write(Utf8JsonWriter writer, Product value, JsonSerializerOptions options)
    {
        string typeName = value.GetType().GetCustomAttribute<ProductCategoryAttribute>()?.Category
            ?? throw new InvalidOperationException($"Тип {value.GetType().Name} не имеет [ProductCategory].");

        using var doc = JsonSerializer.SerializeToDocument(value, value.GetType(), innerOptions);

        writer.WriteStartObject();
        writer.WriteString("type", typeName);
        foreach (var prop in doc.RootElement.EnumerateObject())
            prop.WriteTo(writer);
        writer.WriteEndObject();
    }

    private static Type? FindConcreteType(string typeName) =>
        AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return []; } })
            .FirstOrDefault(t =>
                !t.IsAbstract &&
                typeof(Product).IsAssignableFrom(t) &&
                t.GetCustomAttribute<ProductCategoryAttribute>()?.Category == typeName);
}
