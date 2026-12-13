namespace ElectronicsStore.Exceptions;

public class InvalidDiscountException : ArgumentException
{
    public int AttemptedDiscount { get; }

    public InvalidDiscountException(int discount)
        : base($"Скидка {discount}% недопустима. Допустимый диапазон: 1–99%.")
    {
        AttemptedDiscount = discount;
    }
}

public class ProductNotFoundException : KeyNotFoundException
{
    public ProductNotFoundException(string message) : base(message) { }
}

public class DuplicateProductException : InvalidOperationException
{
    public int ProductId { get; }

    public DuplicateProductException(int id)
        : base($"Продукт с ID={id} уже существует в каталоге.")
    {
        ProductId = id;
    }
}

public class EmptyCatalogException : InvalidOperationException
{
    public EmptyCatalogException()
        : base("Каталог пуст. Операция невозможна.") { }
}
