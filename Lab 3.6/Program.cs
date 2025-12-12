// Абстрактный класс 
public abstract class OrderState
{
    public abstract void ProcessOrder(Order context); // Переход от статуса к статусу
    public abstract string GetStatus(); // Получение статуса
}
// Конкретные состояния
public class NewState : OrderState
{
    public override void ProcessOrder(Order context)
    {
        Console.WriteLine("Заказ переходит в состояние 'В обработке'");
        context.SetState(new ProcessingState());
    }
    public override string GetStatus() { return "Новый"; }
}
public class ProcessingState : OrderState
{
    public override void ProcessOrder(Order context)
    {
        Console.WriteLine("Заказ переходит в состояние 'Отправлен'");
        context.SetState(new ShippedState());
    }
    public override string GetStatus() { return "В обработке"; }
}
public class ShippedState : OrderState
{
    public override void ProcessOrder(Order context)
    {
        Console.WriteLine("Заказ переходит в состояние 'Доставлен'");
        context.SetState(new DeliveredState());
    }
    public override string GetStatus() { return "Отправлен"; }
}

public class DeliveredState : OrderState
{
    public override void ProcessOrder(Order context)
    {
        Console.WriteLine("Заказ уже доставлен.");
    }
    public override string GetStatus() { return "Доставлен"; }
}

public class CancelledState : OrderState
{
    public override void ProcessOrder(Order context)
    {
        Console.WriteLine("Заказ отменен.");
    }
    public override string GetStatus() { return "Отменен"; }
}
// Класс Order
public class Order
{
    private OrderState _state;
    public Order() { _state = new NewState(); } 

    public void SetState(OrderState state) { _state = state; }

    public void Process() { _state.ProcessOrder(this); } 
    public string GetOrderStatus() { return _state.GetStatus(); }
}
public class Proga
{
    public static void Main(string[] args)
    {
        Order order = new Order();
        Console.WriteLine("Начальный статус: " + order.GetOrderStatus()); // Новый
        order.Process();
        Console.WriteLine("Текущий статус: " + order.GetOrderStatus()); // В обработке
        order.Process();
        Console.WriteLine("Текущий статус: " + order.GetOrderStatus()); // Отправлен
        order.Process();
        Console.WriteLine("Текущий статус: " + order.GetOrderStatus()); // Доставлен
    }
}