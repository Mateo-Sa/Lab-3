using System;

// Абстрактный класс Mediator
public abstract class Mediator
{
    public abstract void Notify(Component component, string message);
}
// Базовый класс для компонентов
public abstract class Component
{
    protected Mediator _mediator;

    public Component(Mediator mediator)
    {
        _mediator = mediator;
    }
}
// Конкретные компоненты системы
public class Client : Component
{
    public Client(Mediator mediator) : base(mediator) { }

    public void PlaceOrder(string orderDetails)
    {
        Console.WriteLine($"Клиент размещает заказ: {orderDetails}");
        _mediator.Notify(this, $"Новый заказ: {orderDetails}");
    }

    public void ReceiveConfirmation(string message)
    {
        Console.WriteLine($"Клиент получил подтверждение: {message}");
    }
}

public class Manager : Component
{
    public Manager(Mediator mediator) : base(mediator) { }

    public void ProcessOrder(string orderDetails)
    {
        Console.WriteLine($"Менеджер обрабатывает заказ: {orderDetails}");
        _mediator.Notify(this, $"Запрос на склад: {orderDetails}");
    }

    public void SendConfirmation(Client client, string message)
    {
        Console.WriteLine($"Менеджер отправляет подтверждение клиенту: {message}");
        client.ReceiveConfirmation(message);
    }
}

public class Warehouse : Component
{
    public Warehouse(Mediator mediator) : base(mediator) { }

    public void CheckAvailability(string orderDetails)
    {
        Console.WriteLine($"Склад проверяет наличие товара: {orderDetails}");
        _mediator.Notify(this, $"На складе есть товар: {orderDetails}");
    }

    public void FulfillOrder(Manager manager, Client client, string orderDetails)
    {
        Console.WriteLine($"Склад отгружает заказ: {orderDetails}");
        manager.SendConfirmation(client, $"Заказ {orderDetails} отправлен.");
    }
}

public class OrderMediator : Mediator
{
    public Client Client { get; set; }
    public Manager Manager { get; set; }
    public Warehouse Warehouse { get; set; }

    public override void Notify(Component component, string message)
    {
        if (component is Client)
        {
            Manager.ProcessOrder(message);
        }
        else if (component is Manager)
        {
            Warehouse.CheckAvailability(message);
        }
        else if (component is Warehouse)
        {
            Warehouse.FulfillOrder(Manager, Client, message);
        }
    }
}

public class Proga
{
    public static void Main(string[] args)
    {
        OrderMediator mediator = new OrderMediator();
        Client client = new Client(mediator);
        Manager manager = new Manager(mediator);
        Warehouse warehouse = new Warehouse(mediator);

        mediator.Client = client;
        mediator.Manager = manager;
        mediator.Warehouse = warehouse;

        client.PlaceOrder("Заказ: Книга");
    }
}