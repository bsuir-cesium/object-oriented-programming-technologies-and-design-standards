using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;

namespace ElectronicsStore.Models;

[ProductCategory("Электронное устройство")]
public abstract class ElectronicDevice : Product
{
    private int _warrantyMonths;
    private double _powerConsumptionWatts;

    [JsonPropertyName("warranty")]
    public int WarrantyMonths
    {
        get => _warrantyMonths;
        set => _warrantyMonths = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Гарантия не может быть отрицательной.");
    }

    [JsonPropertyName("power")]
    public double PowerConsumptionWatts
    {
        get => _powerConsumptionWatts;
        set => _powerConsumptionWatts = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Потребление энергии не может быть отрицательным.");
    }

    public ElectronicDevice(int id, string name, decimal price, Manufacturer manufacturer,
        int warrantyMonths, double powerConsumptionWatts)
        : base(id, name, price, manufacturer)
    {
        WarrantyMonths = warrantyMonths;
        PowerConsumptionWatts = powerConsumptionWatts;
    }

    ~ElectronicDevice()
    {
        Console.WriteLine($"  [~ElectronicDevice] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $" | Гарантия: {WarrantyMonths} мес. | Мощность: {PowerConsumptionWatts}W";
    }

    public virtual void TurnOn()
    {
        Console.WriteLine($"  {Name}: устройство включено.");
    }

    public virtual void TurnOff()
    {
        Console.WriteLine($"  {Name}: устройство выключено.");
    }
}
