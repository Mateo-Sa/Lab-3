// Интерфейс итератора для каталога
public interface CatalogIterator
{
    bool HasNext(); 
    Product Next(); 
    List<Product> Next(int count); 
    void Reset(); 
}
// Класс продукта
public class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Popularity { get; set; }

    public override string ToString()
    {
        return $"Имя: {Name}, Категория: {Category}, Цена: {Price}, Популярность: {Popularity}";
    }
}

public class Catalog
{
    private readonly List<Product> _products;

    public Catalog(List<Product> products) => _products = products;
    public CategoryIterator CategoryIterator() => new CategoryIterator(_products);
    public PriceIterator PriceIterator() => new PriceIterator(_products);
    public PopularityIterator PopularityIterator() => new PopularityIterator(_products);

}
public class CategoryIterator : CatalogIterator
{
    private readonly List<Product> _products;
    private int _position = 0;
    public CategoryIterator(List<Product> products) { _products = products; }
    public bool HasNext() => _position < _products.Count;
    public Product Next() => HasNext() ? _products[_position++] : null;
    public List<Product> Next(int count) { throw new NotImplementedException(); }
    public void Reset() { throw new NotImplementedException(); }
}

public class PriceIterator : CatalogIterator
{
    private readonly List<Product> _products;
    private int _position = 0;

    public PriceIterator(List<Product> products) { _products = products.OrderBy(p => p.Price).ToList(); }
    public bool HasNext() => _position < _products.Count;
    public Product Next() => HasNext() ? _products[_position++] : null;
    public List<Product> Next(int count) { throw new NotImplementedException(); }
    public void Reset() { throw new NotImplementedException(); }
}
public class PopularityIterator : CatalogIterator
{
    private readonly List<Product> _products;
    private int _position = 0;

    public PopularityIterator(List<Product> products) { _products = products.OrderBy(p => p.Popularity).ToList(); }
    public bool HasNext() => _position < _products.Count;
    public Product Next() => HasNext() ? _products[_position++] : null;
    public List<Product> Next(int count) { throw new NotImplementedException(); }
    public void Reset() { throw new NotImplementedException(); }
}
public class Proga
{
    public static void Main(string[] args)
    {
        List<Product> productList = new List<Product>()
        {
        new Product { Name = "Продукт A", Category = "Яблоки", Price = 100, Popularity = 10 },
        new Product { Name = "Продукт B", Category = "Книги", Price = 90, Popularity = 5 },
        new Product { Name = "Продукт C", Category = "Компьютеры", Price = 50, Popularity = 8 }
        };

        Catalog catalog = new Catalog(productList);

        // Итератор по категориям
        CategoryIterator categoryIterator = catalog.CategoryIterator();
        Console.WriteLine("Продукты по категориям:");
        while (categoryIterator.HasNext())
        {
            Console.WriteLine(categoryIterator.Next());
        }

        // Итератор по цене
        CatalogIterator priceIterator = catalog.PriceIterator();
        Console.WriteLine("\nПродукты по цене:");
        while (priceIterator.HasNext())
        {
            Console.WriteLine(priceIterator.Next());
        }

        // Итератор по популярности
        CatalogIterator popularityIterator = catalog.PopularityIterator();
        Console.WriteLine("\nПродукты по популярности:");
        while (popularityIterator.HasNext())
        {
            Console.WriteLine(popularityIterator.Next());
        }
    }
}