using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;
using ElectronicsStore.Exceptions;
using ElectronicsStore.Factories;

namespace ElectronicsStore.Models;

[ProductCategory("Наушники")]
public class Headphones : Accessory
{
    private bool _isWireless;
    private bool _hasNoiseCancellation;

    [JsonPropertyName("wireless")]
    public bool IsWireless
    {
        get => _isWireless;
        set => _isWireless = value;
    }

    [JsonPropertyName("anc")]
    public bool HasNoiseCancellation
    {
        get => _hasNoiseCancellation;
        set => _hasNoiseCancellation = value;
    }

    public Headphones(string name, decimal price, Manufacturer manufacturer,
        string compatibleDeviceType, string color,
        bool isWireless, bool hasNoiseCancellation, int id = 0)
        : base(id, name, price, manufacturer, compatibleDeviceType, color)
    {
        IsWireless = isWireless;
        HasNoiseCancellation = hasNoiseCancellation;
    }

    ~Headphones()
    {
        Console.WriteLine($"  [~Headphones] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        string wireless = IsWireless ? "Да" : "Нет";
        string anc = HasNoiseCancellation ? "Да" : "Нет";
        return base.GetInfo() + $" | Беспроводные: {wireless} | Шумоподавление: {anc}";
    }

    public override decimal CalculateDiscount(int percent)
    {
        if (percent < 1 || percent > 99)
            throw new InvalidDiscountException(percent);
        int effectivePercent = IsWireless ? percent + 5 : percent;
        effectivePercent = Math.Min(effectivePercent, 99);
        if (IsWireless)
            Console.WriteLine($"  Бонус +5% для беспроводных наушников! Итого скидка: {effectivePercent}%");
        return Price - Price * effectivePercent / 100m;
    }
}

internal static class HeadphonesRegistration
{
    [ModuleInitializer]
    public static void Register()
    {
        ProductFactory.Instance.RegisterType("Наушники",
            p => new Headphones(
                p.Get<string>("name"), p.Get<decimal>("price"),
                new Manufacturer(p.Get<string>("manufacturer"), p.Get<string>("country")),
                p.Get<string>("compatible"), p.Get<string>("color"),
                p.Get<bool>("wireless"), p.Get<bool>("anc"),
                p.TryGet("id", 0)),
            [
                new("compatible", "Совместимость",  FieldType.String, "CompatibleDeviceType"),
                new("color",      "Цвет",           FieldType.String, "Color"),
                new("wireless",   "Беспроводные",   FieldType.Bool,   "IsWireless"),
                new("anc",        "Шумоподавление", FieldType.Bool,   "HasNoiseCancellation"),
            ]);
    }
}
