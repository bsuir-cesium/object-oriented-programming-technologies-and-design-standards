using System.Reflection;
using ElectronicsStore.Attributes;
using ElectronicsStore.Collections;
using ElectronicsStore.Exceptions;
using ElectronicsStore.Factories;
using ElectronicsStore.Models;
using ElectronicsStore.Plugins;
using ElectronicsStore.Serialization;
using ElectronicsStore.Services;

namespace ElectronicsStore;

class Program
{
    static void Main(string[] args)
    {
        PluginLoader.LoadFrom(Path.Combine(AppContext.BaseDirectory, "plugins"));

        var catalog = new ProductCatalog();
        SeedCatalog(catalog);

        IProductService productService = new ProductService(catalog);

        while (true)
        {
            PrintMenu();
            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();

            try
            {
                switch (input)
                {
                    case "1": ShowAllProducts(productService); break;
                    case "2": ShowByType(productService); break;
                    case "3": AddProduct(productService); break;
                    case "4": FindByName(productService); break;
                    case "5": FindByIndex(productService); break;
                    case "6": RemoveProduct(productService); break;
                    case "7": CalculateDiscount(productService); break;
                    case "8": FindMostExpensive(productService); break;
                    case "9": ShowCategories(); break;
                    case "10": EditProduct(productService); break;
                    case "a": case "A": SaveCatalogText(productService.Catalog); break;
                    case "b": case "B": LoadCatalogText(productService.Catalog); break;
                    case "c": case "C": SaveCatalogJson(productService.Catalog); break;
                    case "d": case "D": LoadCatalogJson(productService.Catalog); break;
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
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Ошибка данных: {ex.Message}");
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
        Console.WriteLine("║  4.  Найти по имени                          ║");
        Console.WriteLine("║  5.  Найти по индексу                        ║");
        Console.WriteLine("║  6.  Удалить продукт по ID                   ║");
        Console.WriteLine("║  7.  Рассчитать скидку                       ║");
        Console.WriteLine("║  8.  Найти самый дорогой продукт             ║");
        Console.WriteLine("║  9.  Показать категории (рефлексия)          ║");
        Console.WriteLine("║ 10.  Редактировать товар                     ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine("║  A.  Сохранить каталог (текст)               ║");
        Console.WriteLine("║  B.  Загрузить каталог (текст)               ║");
        Console.WriteLine("║  C.  Сохранить каталог (JSON)                ║");
        Console.WriteLine("║  D.  Загрузить каталог (JSON)                ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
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

    static void ShowAllProducts(IProductService service)
    {
        Console.WriteLine("\n=== Все продукты ===\n");
        var products = service.GetAllProducts();
        if (products.Count == 0)
            throw new EmptyCatalogException();

        foreach (var p in products)
            Console.WriteLine($"  {p.GetInfo()}\n");
    }

    static void ShowByType(IProductService service)
    {
        Console.WriteLine("\n=== Продукты по типу ===");

        var types = ProductFactory.Instance.AvailableTypes();
        for (int i = 0; i < types.Count; i++)
            Console.WriteLine($"  {i + 1}. {types[i]}");

        Console.Write("Выберите тип: ");
        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > types.Count)
        {
            Console.WriteLine("  Неверный тип.");
            return;
        }

        string selectedCategory = types[choice - 1];
        var productType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return []; } })
            .FirstOrDefault(t => t.GetCustomAttribute<ProductCategoryAttribute>()?.Category == selectedCategory
                              && !t.IsAbstract);

        if (productType == null) { Console.WriteLine("  Тип не найден."); return; }

        Console.WriteLine();
        var filtered = service.GetAllProducts().Where(p => productType.IsInstanceOfType(p)).ToList();
        if (filtered.Count == 0)
        {
            Console.WriteLine($"  Продуктов типа \"{selectedCategory}\" нет.");
            return;
        }
        filtered.ForEach(p => Console.WriteLine($"  {p.GetInfo()}\n"));
    }

    static void AddProduct(IProductService service)
    {
        Console.WriteLine("\n=== Добавить продукт ===");

        var types = ProductFactory.Instance.AvailableTypes();
        for (int i = 0; i < types.Count; i++)
            Console.WriteLine($"  {i + 1}. {types[i]}");

        Console.Write("Выберите тип: ");
        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > types.Count)
        {
            Console.WriteLine("  Неверный тип.");
            return;
        }

        string typeName = types[choice - 1];

        Console.Write("Название: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Производитель: ");
        string mfName = Console.ReadLine() ?? "";
        Console.Write("Страна производителя: ");
        string mfCountry = Console.ReadLine() ?? "";

        var p = new ProductParams();
        p.Set("name", name);
        p.Set("price", price);
        p.Set("manufacturer", mfName);
        p.Set("country", mfCountry);

        foreach (var field in ProductFactory.Instance.FieldsFor(typeName))
        {
            if (field.Type == FieldType.Bool)
            {
                Console.Write($"{field.Label} (да/нет): ");
                p.Set(field.Key, Console.ReadLine()?.ToLower() == "да");
            }
            else
            {
                Console.Write($"{field.Label}: ");
                string input = Console.ReadLine() ?? "";
                object value = field.Type switch
                {
                    FieldType.Int => int.Parse(input),
                    FieldType.Double => double.Parse(input),
                    _ => input,
                };
                p.Set(field.Key, value);
            }
        }

        service.AddProduct(ProductFactory.Instance.Create(typeName, p));
        Console.WriteLine("  Продукт добавлен!");
    }

    static void FindByName(IProductService service)
    {
        Console.Write("\nВведите название продукта: ");
        string name = Console.ReadLine() ?? "";
        var product = service.GetProductByName(name);
        Console.WriteLine($"\n  Найден: {product.GetInfo()}");
    }

    static void FindByIndex(IProductService service)
    {
        Console.Write($"\nВведите индекс (0–{service.GetAllProducts().Count - 1}): ");
        int index = int.Parse(Console.ReadLine() ?? "-1");
        var product = service.GetProductByIndex(index);
        Console.WriteLine($"\n  Найден: {product.GetInfo()}");
    }

    static void RemoveProduct(IProductService service)
    {
        Console.Write("\nВведите ID продукта для удаления: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        service.RemoveProduct(id);
        Console.WriteLine($"  Продукт с ID={id} удалён.");
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    static void CalculateDiscount(IProductService service)
    {
        Console.Write("\nВведите ID продукта: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        var product = service.GetProductById(id);

        Console.Write("Введите процент скидки (1–99): ");
        int percent = int.Parse(Console.ReadLine() ?? "0");

        decimal newPrice = product.CalculateDiscount(percent);
        Console.WriteLine($"\n  Продукт: {product.Name}");
        Console.WriteLine($"  Исходная цена: {product.Price:C}");
        Console.WriteLine($"  Цена со скидкой: {newPrice:C}");
    }

    static void FindMostExpensive(IProductService service)
    {
        var products = service.GetAllProducts();
        if (products.Count == 0) throw new EmptyCatalogException();
        var product = products.OrderByDescending(p => p.Price).First();

        Console.WriteLine($"\n  Самый дорогой продукт:");
        Console.WriteLine($"  {product.GetInfo()}");
    }

    static void EditProduct(IProductService service)
    {
        Console.WriteLine("\n=== Редактировать продукт ===");
        var products = service.GetAllProducts();
        if (products.Count == 0) throw new EmptyCatalogException();

        Console.Write("Введите ID продукта: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("  Неверный ID.");
            return;
        }

        var product = service.GetProductById(id);
        Console.WriteLine($"\nВыбран: {product.Name} (Тип: {product.GetType().Name})");

        var properties = product.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && p.Name != "Id" && p.PropertyType != typeof(Manufacturer))
            .ToList();

        Console.WriteLine("\nДоступные для изменения свойства:");
        for (int i = 0; i < properties.Count; i++)
        {
            var p = properties[i];
            var val = p.GetValue(product);
            Console.WriteLine($"  {i + 1}. {p.Name} (Текущее значение: {val})");
        }

        Console.Write("\nВыберите номер свойства: ");
        if (!int.TryParse(Console.ReadLine(), out int propIndex) || propIndex < 1 || propIndex > properties.Count)
        {
            Console.WriteLine("  Неверный номер свойства.");
            return;
        }

        string propName = properties[propIndex - 1].Name;

        Console.Write($"Введите новое значение для {propName}: ");
        string newValue = Console.ReadLine() ?? "";

        service.EditProductProperty(id, propName, newValue);
        Console.WriteLine("  Свойство успешно обновлено!");
    }

    static void SaveCatalogText(ProductCatalog catalog)
    {
        CatalogTextSerializer.Save(catalog, "catalog.txt");
        Console.WriteLine("  Каталог сохранён в catalog.txt");
    }

    static void LoadCatalogText(ProductCatalog catalog)
    {
        var products = CatalogTextSerializer.Load("catalog.txt");
        catalog.ReplaceAll(products);
        Console.WriteLine($"  Загружено {products.Count} товаров из catalog.txt");
    }

    static void SaveCatalogJson(ProductCatalog catalog)
    {
        CatalogJsonSerializer.Save(catalog, "catalog.json");
        Console.WriteLine("  Каталог сохранён в catalog.json");
    }

    static void LoadCatalogJson(ProductCatalog catalog)
    {
        var products = CatalogJsonSerializer.Load("catalog.json");
        catalog.ReplaceAll(products);
        Console.WriteLine($"  Загружено {products.Count} товаров из catalog.json");
    }

    static void ShowCategories()
    {
        Console.WriteLine("\n=== Категории продуктов (рефлексия) ===\n");

        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return []; } })
            .Where(t => typeof(Product).IsAssignableFrom(t) && t != typeof(Product));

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
