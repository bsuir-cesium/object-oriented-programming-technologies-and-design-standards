using ElectronicsStore.Attributes;
using ElectronicsStore.Exceptions;

namespace ElectronicsStore.Models;

[ProductCategory("Ноутбук")]
public class Laptop : ElectronicDevice
{
    private int _ramGb;
    private double _screenSizeInches;
    private bool _hasTouchScreen;

    public int RamGb
    {
        get => _ramGb;
        set => _ramGb = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "ОЗУ должно быть больше 0.");
    }

    public double ScreenSizeInches
    {
        get => _screenSizeInches;
        set => _screenSizeInches = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Диагональ экрана должна быть больше 0.");
    }

    public bool HasTouchScreen
    {
        get => _hasTouchScreen;
        set => _hasTouchScreen = value;
    }

    public Laptop(string name, decimal price, Manufacturer manufacturer,
        int warrantyMonths, double powerConsumptionWatts,
        int ramGb, double screenSizeInches, bool hasTouchScreen)
        : base(name, price, manufacturer, warrantyMonths, powerConsumptionWatts)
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
