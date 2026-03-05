using ElectronicsStore.Attributes;
using ElectronicsStore.Exceptions;

namespace ElectronicsStore.Models;

[ProductCategory("Наушники")]
public class Headphones : Accessory
{
    private bool _isWireless;
    private bool _hasNoiseCancellation;

    public bool IsWireless
    {
        get => _isWireless;
        set => _isWireless = value;
    }

    public bool HasNoiseCancellation
    {
        get => _hasNoiseCancellation;
        set => _hasNoiseCancellation = value;
    }

    public Headphones(string name, decimal price, Manufacturer manufacturer,
        string compatibleDeviceType, string color,
        bool isWireless, bool hasNoiseCancellation)
        : base(name, price, manufacturer, compatibleDeviceType, color)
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
