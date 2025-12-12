// Абстрактный класс стратегии оплаты 
public abstract class PaymentStrategy
{
    public abstract void ProcessPayment();
}

public class NonCashPayment: PaymentStrategy
{
    public override void ProcessPayment()
    {
        Console.WriteLine($"Безналичный расчет");
    }
}

public class CashPayment : PaymentStrategy
{
    public override void ProcessPayment()
    {
        Console.WriteLine($"Наличный расчет");
    }
}

public class TransferUponReceipt : PaymentStrategy
{
    public override void ProcessPayment()
    {
        Console.WriteLine($"Перевод при получении");
    }
}

// Класс заказа
public class Order
{
    private PaymentStrategy _paymentStrategy;

    public Order(PaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void SetPaymentStrategy(PaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void Payment()
    {
        _paymentStrategy.ProcessPayment();
    }
}

public class Proga
{
    public static void Main(string[] args)
    {
        Order order = new Order(new NonCashPayment());
        order.Payment(); // Безналичные

        order.SetPaymentStrategy(new CashPayment());
        order.Payment(); // Наличные

        order.SetPaymentStrategy(new TransferUponReceipt());
        order.Payment(); // Перевод
        
        // Добавлению нового метода оплаты 
        // 1. Создать новый класс, который наследуется от PaymentStrategy.
        // 2. Реализовать метод в созданном классе.
    }
}
