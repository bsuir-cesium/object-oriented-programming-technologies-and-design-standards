using System.Reflection;
using ElectronicsStore.Attributes;
using ElectronicsStore.Collections;
using ElectronicsStore.Exceptions;
using ElectronicsStore.Models;

namespace ElectronicsStore;

class Program
{
    static void Main(string[] args)
    {
        var catalog = new ProductCatalog();
        SeedCatalog(catalog);

        while (true)
        {
            PrintMenu();
            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();

            try
            {
                switch (input)
                {
                    case "1": ShowAllProducts(catalog); break;
                    case "2": ShowByType(catalog); break;
                    case "3": AddProduct(catalog); break;
                    case "4": FindByName(catalog); break;
                    case "5": FindByIndex(catalog); break;
                    case "6": RemoveProduct(catalog); break;
                    case "7": CalculateDiscount(catalog); break;
                    case "8": FindMostExpensive(catalog); break;
                    case "9": ShowCategories(); break;
                    case "0":
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"  Ошибка ввода: {ex.Message}");
            }
            catch (ProductNotFoundException ex)
            {
                Console.WriteLine($"  Не найдено: {ex.Message}");
            }
            catch (InvalidDiscountException ex)
            {
                Console.WriteLine($"  Ошибка скидки: {ex.Message}");
            }
            catch (EmptyCatalogException ex)
            {
                Console.WriteLine($"  Каталог пуст: {ex.Message}");
            }
            catch (DuplicateProductException ex)
            {
                Console.WriteLine($"  Дубликат: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }

    static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║    Магазин электроники — Учёт товаров        ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine("║  1.  Показать все продукты                   ║");
        Console.WriteLine("║  2.  Показать продукты по типу               ║");
        Console.WriteLine("║  3.  Добавить продукт                        ║");
        Console.WriteLine("║  4.  Найти по имени (индексатор)             ║");
        Console.WriteLine("║  5.  Найти по индексу (индексатор)           ║");
        Console.WriteLine("║  6.  Удалить продукт по ID                   ║");
        Console.WriteLine("║  7.  Рассчитать скидку                       ║");
        Console.WriteLine("║  8.  Найти самый дорогой продукт             ║");
        Console.WriteLine("║  9.  Показать категории (рефлексия)          ║");
        Console.WriteLine("║  0.  Выход                                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");
    }

    static void SeedCatalog(ProductCatalog catalog)
    {
        var apple = new Manufacturer("Apple", "США");
        var samsung = new Manufacturer("Samsung", "Южная Корея");
        var sony = new Manufacturer("Sony", "Япония");
        var lenovo = new Manufacturer("Lenovo", "Китай");

        catalog.Add(new Laptop("MacBook Pro 14", 1999.99m, apple, 24, 65,
            16, 14.2, false));
        catalog.Add(new Laptop("ThinkPad X1 Carbon", 1499.99m, lenovo, 36, 45,
            32, 14.0, true));
        catalog.Add(new Smartphone("iPhone 15 Pro", 1199.99m, apple, 12, 5,
            256, true));
        catalog.Add(new Smartphone("Galaxy S24 Ultra", 1099.99m, samsung, 24, 5,
            512, true));
        catalog.Add(new Headphones("WH-1000XM5", 349.99m, sony,
            "Универсальные", "Чёрный", true, true));
        catalog.Add(new Headphones("Galaxy Buds Pro", 199.99m, samsung,
            "Смартфон", "Белый", true, false));
    }

    static void ShowAllProducts(ProductCatalog catalog)
    {
        Console.WriteLine("\n=== Все продукты ===\n");
        catalog.DisplayAll();
    }

    static void ShowByType(ProductCatalog catalog)
    {
        Console.WriteLine("\n=== Продукты по типу ===");
        Console.WriteLine("  1. Ноутбуки");
        Console.WriteLine("  2. Смартфоны");
        Console.WriteLine("  3. Наушники");
        Console.Write("Выберите тип: ");
        string? choice = Console.ReadLine();

        Console.WriteLine();
        switch (choice)
        {
            case "1":
                var laptops = catalog.GetByType<Laptop>();
                if (laptops.Count == 0) { Console.WriteLine("  Ноутбуков нет."); break; }
                laptops.ForEach(l => Console.WriteLine($"  {l.GetInfo()}\n"));
                break;
            case "2":
                var phones = catalog.GetByType<Smartphone>();
                if (phones.Count == 0) { Console.WriteLine("  Смартфонов нет."); break; }
                phones.ForEach(p => Console.WriteLine($"  {p.GetInfo()}\n"));
                break;
            case "3":
                var headphones = catalog.GetByType<Headphones>();
                if (headphones.Count == 0) { Console.WriteLine("  Наушников нет."); break; }
                headphones.ForEach(h => Console.WriteLine($"  {h.GetInfo()}\n"));
                break;
            default:
                Console.WriteLine("  Неверный тип.");
                break;
        }
    }

    static void AddProduct(ProductCatalog catalog)
    {
        Console.WriteLine("\n=== Добавить продукт ===");
        Console.WriteLine("  1. Ноутбук");
        Console.WriteLine("  2. Смартфон");
        Console.WriteLine("  3. Наушники");
        Console.Write("Выберите тип: ");
        string? type = Console.ReadLine();

        Console.Write("Название: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Производитель: ");
        string mfName = Console.ReadLine() ?? "";
        Console.Write("Страна производителя: ");
        string mfCountry = Console.ReadLine() ?? "";
        var manufacturer = new Manufacturer(mfName, mfCountry);

        switch (type)
        {
            case "1":
                Console.Write("Гарантия (мес.): ");
                int warranty = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Мощность (W): ");
                double power = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("ОЗУ (GB): ");
                int ram = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Диагональ экрана (дюймы): ");
                double screen = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Сенсорный экран (да/нет): ");
                bool touch = Console.ReadLine()?.ToLower() == "да";
                catalog.Add(new Laptop(name, price, manufacturer, warranty, power, ram, screen, touch));
                Console.WriteLine("  Ноутбук добавлен!");
                break;
            case "2":
                Console.Write("Гарантия (мес.): ");
                int wPhone = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Мощность (W): ");
                double pPhone = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Память (GB): ");
                int storage = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("NFC (да/нет): ");
                bool nfc = Console.ReadLine()?.ToLower() == "да";
                catalog.Add(new Smartphone(name, price, manufacturer, wPhone, pPhone, storage, nfc));
                Console.WriteLine("  Смартфон добавлен!");
                break;
            case "3":
                Console.Write("Совместимость: ");
                string compat = Console.ReadLine() ?? "";
                Console.Write("Цвет: ");
                string color = Console.ReadLine() ?? "";
                Console.Write("Беспроводные (да/нет): ");
                bool wireless = Console.ReadLine()?.ToLower() == "да";
                Console.Write("Шумоподавление (да/нет): ");
                bool anc = Console.ReadLine()?.ToLower() == "да";
                catalog.Add(new Headphones(name, price, manufacturer, compat, color, wireless, anc));
                Console.WriteLine("  Наушники добавлены!");
                break;
            default:
                Console.WriteLine("  Неверный тип.");
                break;
        }
    }

    static void FindByName(ProductCatalog catalog)
    {
        Console.Write("\nВведите название продукта: ");
        string name = Console.ReadLine() ?? "";
        var product = catalog[name];
        Console.WriteLine($"\n  Найден: {product.GetInfo()}");
    }

    static void FindByIndex(ProductCatalog catalog)
    {
        Console.Write($"\nВведите индекс (0–{catalog.Count - 1}): ");
        int index = int.Parse(Console.ReadLine() ?? "-1");
        var product = catalog[index];
        Console.WriteLine($"\n  Найден: {product.GetInfo()}");
    }

    static void RemoveProduct(ProductCatalog catalog)
    {
        Console.Write("\nВведите ID продукта для удаления: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        catalog.Remove(id);
        Console.WriteLine($"  Продукт с ID={id} удалён.");
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    static void CalculateDiscount(ProductCatalog catalog)
    {
        Console.Write("\nВведите ID продукта: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        var products = catalog.GetAll();
        var product = products.FirstOrDefault(p => p.Id == id)
            ?? throw new ProductNotFoundException($"Продукт с ID={id} не найден.");

        Console.Write("Введите процент скидки (1–99): ");
        int percent = int.Parse(Console.ReadLine() ?? "0");

        decimal newPrice = product.CalculateDiscount(percent);
        Console.WriteLine($"\n  Продукт: {product.Name}");
        Console.WriteLine($"  Исходная цена: {product.Price:C}");
        Console.WriteLine($"  Цена со скидкой: {newPrice:C}");
    }

    static void FindMostExpensive(ProductCatalog catalog)
    {
        var product = catalog.FindMostExpensive();
        Console.WriteLine($"\n  Самый дорогой продукт:");
        Console.WriteLine($"  {product.GetInfo()}");
    }

    static void ShowCategories()
    {
        Console.WriteLine("\n=== Категории продуктов (рефлексия) ===\n");

        Type[] types =
        [
            typeof(ElectronicDevice),
            typeof(Accessory),
            typeof(Laptop),
            typeof(Smartphone),
            typeof(Headphones)
        ];

        foreach (var type in types)
        {
            var attr = type.GetCustomAttribute<ProductCategoryAttribute>();
            if (attr != null)
            {
                Console.WriteLine($"  Класс: {type.Name,-20} Категория: {attr.Category}");
            }
            else
            {
                Console.WriteLine($"  Класс: {type.Name,-20} [атрибут не задан]");
            }
        }
    }

}
