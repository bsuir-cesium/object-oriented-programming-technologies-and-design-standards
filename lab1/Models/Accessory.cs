using ElectronicsStore.Attributes;

namespace ElectronicsStore.Models;

[ProductCategory("Аксессуар")]
public class Accessory : Product
{
    private string _compatibleDeviceType = null!;
    private string _color = null!;

    public string CompatibleDeviceType
    {
        get => _compatibleDeviceType;
        set => _compatibleDeviceType = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Тип совместимого устройства не может быть пустым.");
    }

    public string Color
    {
        get => _color;
        set => _color = value ?? "Не указан";
    }

    public Accessory(string name, decimal price, Manufacturer manufacturer,
        string compatibleDeviceType, string color)
        : base(name, price, manufacturer)
    {
        CompatibleDeviceType = compatibleDeviceType;
        Color = color;
    }

    ~Accessory()
    {
        Console.WriteLine($"  [~Accessory] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $" | Совместимость: {CompatibleDeviceType} | Цвет: {Color}";
    }
}
