using System.Text.Json.Serialization;
using ElectronicsStore.Exceptions;

namespace ElectronicsStore.Models;

public abstract class Product
{
    private static int _nextId = 1;

    private readonly int _id;
    private string _name = null!;
    private decimal _price;
    private Manufacturer _manufacturer = null!;

    [JsonPropertyName("id")]
    public int Id => _id;

    [JsonPropertyName("name")]
    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Название продукта не может быть пустым.");
    }

    [JsonPropertyName("price")]
    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Цена должна быть больше 0.");
            _price = value;
        }
    }

    [JsonPropertyName("manufacturer")]
    public Manufacturer Manufacturer
    {
        get => _manufacturer;
        set => _manufacturer = value ?? throw new ArgumentNullException(nameof(value));
    }

    protected Product(int id, string name, decimal price, Manufacturer manufacturer)
    {
        if (id > 0)
        {
            _id = id;
            if (id >= _nextId) _nextId = id + 1;
        }
        else
        {
            _id = _nextId++;
        }
        Name = name;
        Price = price;
        Manufacturer = manufacturer;
    }

    ~Product()
    {
        Console.WriteLine($"  [~Product] Деструктор: {Name} (ID={Id})");
    }

    public virtual string GetInfo()
    {
        return $"[ID:{Id}] {Name} — {Price:C} | Производитель: {Manufacturer}";
    }

    public virtual decimal CalculateDiscount(int percent)
    {
        if (percent < 1 || percent > 99)
            throw new InvalidDiscountException(percent);
        return Price - Price * percent / 100m;
    }

    public override string ToString() => GetInfo();
}
