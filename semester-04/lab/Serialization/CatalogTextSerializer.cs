using System.Globalization;
using ElectronicsStore.Collections;
using ElectronicsStore.Factories;
using ElectronicsStore.Models;

namespace ElectronicsStore.Serialization;

public static class CatalogTextSerializer
{
    public static void Save(ProductCatalog catalog, string filePath)
    {
        var factory = ProductFactory.Instance;
        var lines = new List<string>
        {
            "# ElectronicsStore Catalog",
            $"# Generated: {DateTime.Now:O}",
            ""
        };

        foreach (var product in catalog.GetAll())
        {
            string typeName = factory.GetTypeName(product);
            var fields = factory.FieldsFor(typeName);

            lines.Add($"[{typeName}]");
            lines.Add($"id={product.Id}");
            lines.Add($"name={product.Name}");
            lines.Add($"price={product.Price.ToString(CultureInfo.InvariantCulture)}");
            lines.Add($"manufacturer={product.Manufacturer.Name}");
            lines.Add($"country={product.Manufacturer.Country}");

            foreach (var field in fields)
                lines.Add($"{field.Key}={ReadFieldValue(product, field)}");

            lines.Add("");
        }

        File.WriteAllLines(filePath, lines);
    }

    public static List<Product> Load(string filePath)
    {
        if (!File.Exists(filePath))
            return [];

        var factory = ProductFactory.Instance;
        var products = new List<Product>();

        string? currentType = null;
        var currentKv = new Dictionary<string, string>();

        foreach (var rawLine in File.ReadAllLines(filePath))
        {
            string line = rawLine.Trim();

            if (line.StartsWith('#'))
                continue;

            if (line.Length == 0)
            {
                if (currentType != null && currentKv.Count > 0)
                {
                    products.Add(BuildProduct(factory, currentType, currentKv));
                    currentType = null;
                    currentKv = [];
                }
                continue;
            }

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                currentType = line[1..^1];
                currentKv = [];
                continue;
            }

            int eq = line.IndexOf('=');
            if (eq > 0 && currentType != null)
                currentKv[line[..eq]] = line[(eq + 1)..];
        }

        if (currentType != null && currentKv.Count > 0)
            products.Add(BuildProduct(factory, currentType, currentKv));

        return products;
    }

    private static string ReadFieldValue(Product product, FieldSpec field)
    {
        var val = product.GetType().GetProperty(field.PropertyName)!.GetValue(product)!;
        return Convert.ToString(val, CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static Product BuildProduct(ProductFactory factory, string typeName, Dictionary<string, string> kv)
    {
        var fields = factory.FieldsFor(typeName);
        var p = new ProductParams();

        p.Set("id",           int.Parse(kv["id"]));
        p.Set("name",         kv["name"]);
        p.Set("price",        decimal.Parse(kv["price"], CultureInfo.InvariantCulture));
        p.Set("manufacturer", kv["manufacturer"]);
        p.Set("country",      kv["country"]);

        foreach (var field in fields)
        {
            object value = field.Type switch
            {
                FieldType.Int    => int.Parse(kv[field.Key]),
                FieldType.Double => double.Parse(kv[field.Key], CultureInfo.InvariantCulture),
                FieldType.Bool   => bool.Parse(kv[field.Key]),
                _                => kv[field.Key],
            };
            p.Set(field.Key, value);
        }

        return factory.Create(typeName, p);
    }
}
