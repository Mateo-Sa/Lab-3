
// Классы: Компонент, Продукт, Коробки взяты из Лабораторной работы № 2 и слегка изменены.
public abstract class Component
{
    public abstract decimal GetPrice();
    public abstract void Accept(Visitor visitor); // Метод для работы с Visitor
}

// Класс продукта
public class Product : Component
{
    private decimal price;

    public Product(decimal price)
    {
        this.price = price;
    }
    public override decimal GetPrice()
    {
        return price;
    }

    public override void Accept(Visitor visitor)
    {
        visitor.VisitProduct(this); // Продукт передается посетителю 
    }
}

// Класс коробки
public class Box : Component
{
    private List<Component> components = new List<Component>();
    public void Add(Component component)
    {
        components.Add(component);
    }
    public override decimal GetPrice()
    {
        decimal total = 0;
        foreach (Component component in components)
        {
            total += component.GetPrice();
        }
        return total;
    }

    public override void Accept(Visitor visitor)
    {
        visitor.VisitBox(this); 
        foreach (Component component in components)
        {
            component.Accept(visitor); 
        }
    }
}

// Абстрактный класс для посетителей
public interface Visitor
{
    void VisitProduct(Product product);
    void VisitBox(Box box);
}

// Расчет стоимости доставки
public class DeliveryCostCalculator : Visitor
{
    public decimal TotalDeliveryCost { get; set; }

    public void VisitProduct(Product product)
    {
        TotalDeliveryCost += product.GetPrice() * 1.05m; // Доставка 5% от цены
    }

    public void VisitBox(Box box)
    {
        TotalDeliveryCost += 5; // Добавляем фиксированную стоимость за коробку.
    }
}

// Расчет налога
public class TaxCalculator : Visitor
{
    public decimal TotalTax { get; set; }

    public void VisitProduct(Product product)
    {
        TotalTax += product.GetPrice() * 0.1m; // Налог на товар 10%
    }

    public void VisitBox(Box box)
    {
        TotalTax += box.GetPrice() * 0.01m; // Налог на коробку 1%
    }
}

public class Proga
{
    public static void Main(string[] args)
    {
        Product product1 = new Product(100);
        Product product2 = new Product(50);

        Box box = new Box();
        box.Add(product1);
        box.Add(product2);

        DeliveryCostCalculator deliveryCalc = new DeliveryCostCalculator();
        TaxCalculator taxCalc = new TaxCalculator();

        box.Accept(deliveryCalc);
        box.Accept(taxCalc);

        Console.WriteLine("Стоимость доставки: " + deliveryCalc.TotalDeliveryCost);
        Console.WriteLine("Сумма налога: " + taxCalc.TotalTax);

    }
}