
public abstract class Handler
{
    private Handler _nextHandler;

    // Установка следующего обработчика в цепочке
    public Handler SetNext(Handler handler)
    {
        this._nextHandler = handler;
        return handler;
    }

    // Обработка или передача запроса следующему обработчику
    public virtual string HandleRequest(ReturnRequest request)
    {
        if (_nextHandler != null)
        {
            return _nextHandler.HandleRequest(request);
        }
        else
        {
            return null; 
        }
    }
}
// Конкретные обработчики
public class ManagerHandler : Handler
{
    public override string HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= 80)
        {
            return $"Запрос на возврат обработан менеджером на сумму {request.Amount}";
        }
        else
        {
            return base.HandleRequest(request);
        }
    }
}
public class SupervisorHandler : Handler
{
    public override string HandleRequest(ReturnRequest request)
    {
        if (request.Amount > 100 && request.Amount <= 500)
        {
            return $"Запрос на возврат обработан руководителем на сумму {request.Amount}";
        }
        else
        {
            return base.HandleRequest(request);
        }
    }
}
public class SupportHandler : Handler
{
    public override string HandleRequest(ReturnRequest request)
    {
            return $"Запрос на возврат обработан службой поддержки на сумму {request.Amount}";
    }
}
// Класс запроса
public class ReturnRequest
{
    public double Amount { get; set; }
}

public class Proga
{
    public static void Main(string[] args)
    {
        var manager = new ManagerHandler();
        var supervisor = new SupervisorHandler();
        var support = new SupportHandler();

        manager.SetNext(supervisor).SetNext(support); // Построение цепочки

        var request1 = new ReturnRequest { Amount = 70 };
        var result1 = manager.HandleRequest(request1);
        Console.WriteLine(result1);

        var request2 = new ReturnRequest { Amount = 300 };
        var result2 = manager.HandleRequest(request2);
        Console.WriteLine(result2);

        var request3 = new ReturnRequest { Amount = 600 };
        var result3 = manager.HandleRequest(request3);
        Console.WriteLine(result3);

        var request4 = new ReturnRequest { Amount = 90 };
        var result4 = manager.HandleRequest(request4);
        Console.WriteLine(result4);
    }
}