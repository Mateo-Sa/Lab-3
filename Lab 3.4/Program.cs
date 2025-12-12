
// Абстрактный класс обработки заказа
public abstract class OrderProcessing
{
    public void ProcessOrder()
    {
        SelectItems();
        CheckoutOrder();
        MakePayment();
        SelectDeliveryMethod(); 
        DeliverOrder();
    }

    protected virtual void SelectItems() { Console.WriteLine("Выбор товаров."); }
    protected virtual void CheckoutOrder() { Console.WriteLine("Оформление заказа."); }
    protected virtual void MakePayment() { Console.WriteLine("Оплата заказа."); }
    protected virtual void DeliverOrder() { Console.WriteLine("Доставка заказа."); }

    protected abstract void SelectDeliveryMethod();
}

public class StandardOrderProcessing : OrderProcessing
{
    protected override void SelectDeliveryMethod() { Console.WriteLine("Выбран стандартный способ доставки."); }
}

public class ExpressOrderProcessing : OrderProcessing
{
    protected override void SelectDeliveryMethod() { Console.WriteLine("Выбран экспресс-способ доставки."); }
}

public class Order
{
    private OrderProcessing _orderProcessing;

    public Order(OrderProcessing orderProcessing)
    {
        _orderProcessing = orderProcessing;
    }

    public void Process()
    {
        _orderProcessing.ProcessOrder();
    }
}
public class Proga
{
    public static void Main(string[] args)
    {
        Order standardOrder = new Order(new StandardOrderProcessing());
        standardOrder.Process();


        Order expressOrder = new Order(new ExpressOrderProcessing());
        expressOrder.Process();
    }
}