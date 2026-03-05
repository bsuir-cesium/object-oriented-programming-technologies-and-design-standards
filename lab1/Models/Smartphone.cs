using ElectronicsStore.Attributes;

namespace ElectronicsStore.Models;

[ProductCategory("Смартфон")]
public class Smartphone : ElectronicDevice
{
    private int _storageGb;
    private bool _hasNfc;

    public int StorageGb
    {
        get => _storageGb;
        set => _storageGb = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Объём памяти должен быть больше 0.");
    }

    public bool HasNfc
    {
        get => _hasNfc;
        set => _hasNfc = value;
    }

    public Smartphone(string name, decimal price, Manufacturer manufacturer,
        int warrantyMonths, double powerConsumptionWatts,
        int storageGb, bool hasNfc)
        : base(name, price, manufacturer, warrantyMonths, powerConsumptionWatts)
    {
        StorageGb = storageGb;
        HasNfc = hasNfc;
    }

    ~Smartphone()
    {
        Console.WriteLine($"  [~Smartphone] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        string nfc = HasNfc ? "Да" : "Нет";
        return base.GetInfo() + $" | Память: {StorageGb}GB | NFC: {nfc}";
    }

    public override void TurnOn()
    {
        Console.WriteLine($"  {Name}: смартфон включается... Разблокируйте экран.");
    }
}
