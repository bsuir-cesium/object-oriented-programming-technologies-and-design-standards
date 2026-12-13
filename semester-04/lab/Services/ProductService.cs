using System.Reflection;
using ElectronicsStore.Collections;
using ElectronicsStore.Exceptions;
using ElectronicsStore.Models;

namespace ElectronicsStore.Services;

public class ProductService : IProductService
{
    private readonly ProductCatalog _catalog;

    public ProductService(ProductCatalog catalog)
    {
        _catalog = catalog;
    }

    public ProductCatalog Catalog => _catalog;

    public void AddProduct(Product product)
    {
        _catalog.Add(product);
    }

    public void RemoveProduct(int id)
    {
        _catalog.Remove(id);
    }

    public Product GetProductByName(string name) => _catalog[name];

    public Product GetProductByIndex(int index) => _catalog[index];

    public Product GetProductById(int id)
    {
        var product = _catalog.GetAll().FirstOrDefault(p => p.Id == id);
        if (product == null) throw new ProductNotFoundException($"Продукт с ID={id} не найден.");
        return product;
    }

    public List<Product> GetAllProducts() => _catalog.GetAll();

    public void EditProductProperty(int id, string propertyName, string newValue)
    {
        var product = GetProductById(id);
        var property = product.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (property == null || !property.CanWrite)
            throw new ArgumentException($"Свойство {propertyName} не найдено или недоступно для изменения.");

        if (property.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Нельзя изменить ID продукта.");

        if (property.PropertyType == typeof(Manufacturer))
            throw new ArgumentException("Редактирование объекта производителя целиком как строки не поддерживается.");

        object convertedValue;
        try
        {
            var targetType = property.PropertyType;
            if (targetType == typeof(bool))
            {
                convertedValue = newValue.Equals("да", StringComparison.OrdinalIgnoreCase) ||
                                 newValue.Equals("true", StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                convertedValue = Convert.ChangeType(newValue, targetType);
            }
        }
        catch
        {
            throw new ArgumentException($"Не удалось преобразовать значение '{newValue}' в тип {property.PropertyType.Name}.");
        }

        try
        {
            property.SetValue(product, convertedValue);
        }
        catch (TargetInvocationException ex)
        {
            throw ex.InnerException ?? ex;
        }
    }
}