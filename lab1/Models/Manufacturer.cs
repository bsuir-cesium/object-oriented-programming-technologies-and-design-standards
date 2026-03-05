namespace ElectronicsStore.Models;

public class Manufacturer
{
    private string _name = null!;
    private string _country = null!;

    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Название производителя не может быть пустым.");
    }

    public string Country
    {
        get => _country;
        set => _country = value ?? "Неизвестно";
    }

    public Manufacturer(string name, string country)
    {
        Name = name;
        Country = country;
    }

    public override string ToString() => $"{Name} ({Country})";
}
