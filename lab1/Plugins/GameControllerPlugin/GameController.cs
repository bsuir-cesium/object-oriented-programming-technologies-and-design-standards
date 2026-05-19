using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using ElectronicsStore.Attributes;
using ElectronicsStore.Factories;
using ElectronicsStore.Models;

namespace GameControllerPlugin;

[ProductCategory("Геймпад")]
public class GameController : Accessory
{
    private bool _isWireless;
    private bool _hasVibration;

    [JsonPropertyName("wireless")]
    public bool IsWireless
    {
        get => _isWireless;
        set => _isWireless = value;
    }

    [JsonPropertyName("vibration")]
    public bool HasVibration
    {
        get => _hasVibration;
        set => _hasVibration = value;
    }

    public GameController(string name, decimal price, Manufacturer manufacturer,
        string compatibleDeviceType, string color,
        bool isWireless, bool hasVibration, int id = 0)
        : base(id, name, price, manufacturer, compatibleDeviceType, color)
    {
        IsWireless = isWireless;
        HasVibration = hasVibration;
    }

    ~GameController()
    {
        Console.WriteLine($"  [~GameController] Деструктор: {Name}");
    }

    public override string GetInfo()
    {
        string wireless = IsWireless ? "Да" : "Нет";
        string vibration = HasVibration ? "Да" : "Нет";
        return base.GetInfo() + $" | Беспроводной: {wireless} | Вибрация: {vibration}";
    }
}

internal static class GameControllerRegistration
{
    [ModuleInitializer]
    public static void Register()
    {
        ProductFactory.Instance.RegisterType("Геймпад",
            p => new GameController(
                p.Get<string>("name"), p.Get<decimal>("price"),
                new Manufacturer(p.Get<string>("manufacturer"), p.Get<string>("country")),
                p.Get<string>("compatible"), p.Get<string>("color"),
                p.Get<bool>("wireless"), p.Get<bool>("vibration"),
                p.TryGet("id", 0)),
            [
                new("compatible", "Совместимость",  FieldType.String, "CompatibleDeviceType"),
                new("color",      "Цвет",           FieldType.String, "Color"),
                new("wireless",   "Беспроводной",   FieldType.Bool,   "IsWireless"),
                new("vibration",  "Вибрация",       FieldType.Bool,   "HasVibration"),
            ]);
    }
}
