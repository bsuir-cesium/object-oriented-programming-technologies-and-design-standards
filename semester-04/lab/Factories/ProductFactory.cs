using System.Reflection;
using ElectronicsStore.Attributes;
using ElectronicsStore.Models;

namespace ElectronicsStore.Factories;

public class ProductFactory
{
    public static ProductFactory Instance { get; } = new();

    private readonly Dictionary<string, TypeEntry> _types = new();

    private record TypeEntry(Func<ProductParams, Product> Creator, FieldSpec[] Fields);

    public bool RegisterType(string typeName, Func<ProductParams, Product> creator, FieldSpec[] fields)
    {
        return _types.TryAdd(typeName, new TypeEntry(creator, fields));
    }

    public List<string> AvailableTypes() => _types.Keys.ToList();

    public FieldSpec[] FieldsFor(string typeName) => _types[typeName].Fields;

    public Product Create(string typeName, ProductParams p) => _types[typeName].Creator(p);

    public string GetTypeName(Product product) =>
        product.GetType().GetCustomAttribute<ProductCategoryAttribute>()?.Category
        ?? throw new InvalidOperationException(
            $"Тип {product.GetType().Name} не имеет атрибута ProductCategory.");
}
