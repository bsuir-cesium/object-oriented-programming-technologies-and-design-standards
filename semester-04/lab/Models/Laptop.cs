using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;
using ElectronicsStore.Exceptions;
using ElectronicsStore.Factories;

namespace ElectronicsStore.Models;

[ProductCategory("Ноутбук")]
public class Laptop : ElectronicDevice
{
    private int _ramGb;
    private double _screenSizeInches;
    private bool _hasTouchScreen;

    [JsonPropertyName("ram")]
    public int RamGb
    {
        get => _ramGb;
        set => _ramGb = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "ОЗУ должно быть больше 0.");
    }

    [JsonPropertyName("screen")]
    public double ScreenSizeInches
    {
        get => _screenSizeInches;
        set => _screenSizeInches = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Диагональ экрана должна быть больше 0.");
    }

    [JsonPropertyName("touch")]
    public bool HasTouchScreen
    {
        get => _hasTouchScreen;
        set => _hasTouchScreen = value;
    }

    public Laptop(string name, decimal price, Manufacturer manufacturer,
        int warrantyMonths, double powerConsumptionWatts,
        int ramGb, double screenSizeInches, bool hasTouchScreen, int id = 0)
        : base(id, name, price, manufacturer, warrantyMonths, powerConsumptionWatts)
    {
        RamGb = ramGb;
        ScreenSizeInches = screenSizeInches;
        HasTouchScreen = hasTouchScreen;
    }

    ~Laptop()
    {
        Console.WriteLine($"  [~Laptop] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        string touch = HasTouchScreen ? "Да" : "Нет";
        return base.GetInfo() + $" | ОЗУ: {RamGb}GB | Экран: {ScreenSizeInches}\" | Сенсорный: {touch}";
    }

    public override void TurnOn()
    {
        Console.WriteLine($"  {Name}: ноутбук загружается... Добро пожаловать!");
    }

    public override decimal CalculateDiscount(int percent)
    {
        if (percent < 1 || percent > 99)
            throw new InvalidDiscountException(percent);
        int effectivePercent = Math.Min(percent, 30);
        if (effectivePercent < percent)
            Console.WriteLine($"  Максимальная скидка на ноутбуки — 30%. Применено: {effectivePercent}%");
        return Price - Price * effectivePercent / 100m;
    }
}

internal static class LaptopRegistration
{
    [ModuleInitializer]
    public static void Register()
    {
        ProductFactory.Instance.RegisterType("Ноутбук",
            p => new Laptop(
                p.Get<string>("name"), p.Get<decimal>("price"),
                new Manufacturer(p.Get<string>("manufacturer"), p.Get<string>("country")),
                p.Get<int>("warranty"), p.Get<double>("power"),
                p.Get<int>("ram"), p.Get<double>("screen"),
                p.Get<bool>("touch"),
                p.TryGet("id", 0)),
            [
                new("warranty", "Гарантия (мес.)", FieldType.Int,    "WarrantyMonths"),
                new("power",    "Мощность (W)",    FieldType.Double,  "PowerConsumptionWatts"),
                new("ram",      "ОЗУ (GB)",        FieldType.Int,     "RamGb"),
                new("screen",   "Диагональ (дюймы)", FieldType.Double,"ScreenSizeInches"),
                new("touch",    "Сенсорный экран", FieldType.Bool,    "HasTouchScreen"),
            ]);
    }
}
