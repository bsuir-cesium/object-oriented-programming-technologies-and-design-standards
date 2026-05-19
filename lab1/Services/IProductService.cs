using ElectronicsStore.Collections;
using ElectronicsStore.Models;

namespace ElectronicsStore.Services;

public interface IProductService
{
    ProductCatalog Catalog { get; }
    void AddProduct(Product product);
    void RemoveProduct(int id);
    Product GetProductByName(string name);
    Product GetProductByIndex(int index);
    Product GetProductById(int id);
    List<Product> GetAllProducts();
    void EditProductProperty(int id, string propertyName, string newValue);
}