using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;
using ElectronicsStore.Factories;

namespace ElectronicsStore.Models;

[ProductCategory("Смартфон")]
public class Smartphone : ElectronicDevice
{
    private int _storageGb;
    private bool _hasNfc;

    [JsonPropertyName("storage")]
    public int StorageGb
    {
        get => _storageGb;
        set => _storageGb = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Объём памяти должен быть больше 0.");
    }

    [JsonPropertyName("nfc")]
    public bool HasNfc
    {
        get => _hasNfc;
        set => _hasNfc = value;
    }

    public Smartphone(string name, decimal price, Manufacturer manufacturer,
        int warrantyMonths, double powerConsumptionWatts,
        int storageGb, bool hasNfc, int id = 0)
        : base(id, name, price, manufacturer, warrantyMonths, powerConsumptionWatts)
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

internal static class SmartphoneRegistration
{
    [ModuleInitializer]
    public static void Register()
    {
        ProductFactory.Instance.RegisterType("Смартфон",
            p => new Smartphone(
                p.Get<string>("name"), p.Get<decimal>("price"),
                new Manufacturer(p.Get<string>("manufacturer"), p.Get<string>("country")),
                p.Get<int>("warranty"), p.Get<double>("power"),
                p.Get<int>("storage"), p.Get<bool>("nfc"),
                p.TryGet("id", 0)),
            [
                new("warranty", "Гарантия (мес.)", FieldType.Int,   "WarrantyMonths"),
                new("power",    "Мощность (W)",    FieldType.Double, "PowerConsumptionWatts"),
                new("storage",  "Память (GB)",     FieldType.Int,   "StorageGb"),
                new("nfc",      "NFC",             FieldType.Bool,  "HasNfc"),
            ]);
    }
}
