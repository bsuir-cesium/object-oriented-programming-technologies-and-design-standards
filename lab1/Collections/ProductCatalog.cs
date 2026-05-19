using ElectronicsStore.Exceptions;
using ElectronicsStore.Models;

namespace ElectronicsStore.Collections;

public class ProductCatalog
{
    private readonly List<Product> _products = [];

    public int Count => _products.Count;

    public Product this[int index]
    {
        get
        {
            if (index < 0 || index >= _products.Count)
                throw new ProductNotFoundException($"Продукт с индексом {index} не найден.");
            return _products[index];
        }
        set
        {
            if (index < 0 || index >= _products.Count)
                throw new ProductNotFoundException($"Продукт с индексом {index} не найден.");
            _products[index] = value;
        }
    }

    public Product this[string name]
    {
        get
        {
            var product = _products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return product ?? throw new ProductNotFoundException($"Продукт '{name}' не найден.");
        }
    }

    public void Add(Product product)
    {
        if (_products.Any(p => p.Id == product.Id))
            throw new DuplicateProductException(product.Id);
        _products.Add(product);
    }

    public bool Remove(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ProductNotFoundException($"Продукт с ID={id} не найден.");
        return _products.Remove(product);
    }

    public List<T> GetByType<T>() where T : Product
    {
        return _products.OfType<T>().ToList();
    }

    public void DisplayAll()
    {
        if (_products.Count == 0)
            throw new EmptyCatalogException();

        foreach (var product in _products)
        {
            Console.WriteLine($"  {product.GetInfo()}");
            Console.WriteLine();
        }
    }

    public Product FindMostExpensive()
    {
        if (_products.Count == 0)
            throw new EmptyCatalogException();

        return _products.OrderByDescending(p => p.Price).First();
    }

    public List<Product> GetAll() => new(_products);

    public void ReplaceAll(IEnumerable<Product> products)
    {
        _products.Clear();
        foreach (var p in products)
            _products.Add(p);
    }
}
