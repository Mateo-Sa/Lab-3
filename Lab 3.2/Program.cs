
public abstract class Observer
{
    public abstract void UpdateStatus(Order order);
}

public class Order
{
    private List<Observer> _observers = new List<Observer>();
    public string Status { get; set; }

    public void AddObserver(Observer observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(Observer observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.UpdateStatus(this);
        }
    }

    public void SetStatus(string status)
    {
        Status = status;
        NotifyObservers();
    }
}

public class ClientNotification : Observer
{
    public override void UpdateStatus(Order order)
    {
        Console.WriteLine($"Уведомление клиенту: Статус заказа'{order.Status}'");
    }
}

public class ManagerNotification : Observer
{
    public override void UpdateStatus(Order order)
    {
        Console.WriteLine($"Уведомление для менеджера: Статус заказа'{order.Status}'");
    }
}

public class AnalyticsSystem : Observer
{
    public override void UpdateStatus(Order order)
    {
        Console.WriteLine($"Аналитическая система: Статус заказа'{order.Status}'");
    }
}

public class Proga
{
    public static void Main(string[] args)
    {
        Order order = new Order();
        ClientNotification client = new ClientNotification();
        ManagerNotification manager = new ManagerNotification();
        AnalyticsSystem analytics = new AnalyticsSystem();

        order.AddObserver(client);
        order.AddObserver(manager);
        order.AddObserver(analytics);

        order.SetStatus("Оформлен");
        order.SetStatus("В обработке");
        order.SetStatus("Отправлен");

        order.RemoveObserver(manager); 

        order.SetStatus("Доставлен");
    }
}
