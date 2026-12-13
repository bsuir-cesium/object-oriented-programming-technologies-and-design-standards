namespace ElectronicsStore.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public class ProductCategoryAttribute(string category) : Attribute
{
    public string Category { get; } = category;
}
