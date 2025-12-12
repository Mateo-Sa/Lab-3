// Абстрактный класс Command
public abstract class Command
{
    public abstract void Execute();
}
public class MoveUpCommand : Command
{
    private readonly Elevator _elevator;
    public MoveUpCommand(Elevator elevator) { _elevator = elevator; }
    public override void Execute() { _elevator.Floor(_elevator.CurrentFloor + 1,"куда-то вверх"); } 
}
public class MoveDownCommand : Command
{
    private readonly Elevator _elevator;
    public MoveDownCommand(Elevator elevator) { _elevator = elevator; }
    public override void Execute() { _elevator.Floor(_elevator.CurrentFloor - 1, "куда-то вниз"); }
}
public class OpenDoorCommand : Command
{
    private readonly Elevator _elevator;
    public OpenDoorCommand(Elevator elevator) { _elevator = elevator; }
    public override void Execute() { Console.WriteLine("Дверь открыта"); }
}
public class CloseDoorCommand : Command
{
    private readonly Elevator _elevator;
    public CloseDoorCommand(Elevator elevator) { _elevator = elevator; }
    public override void Execute() { Console.WriteLine("Дверь закрыта"); }
}
// История выполненных команд
public class CommandHistory
{
    private readonly Stack<Command> _commands = new Stack<Command>();

    public void Push(Command command) => _commands.Push(command);
    public Command? Pop() => _commands.Count > 0 ? _commands.Pop() : null;
}

// Управление лифтом
public class LiftControl
{
    private readonly CommandHistory _history = new CommandHistory();

    public void ExecuteCommand(Command command)
    {
        command.Execute();
        _history.Push(command); // Выполнить и сохранить
    }

    public void UndoLastCommand()
    {
        Command command = _history.Pop();
        Console.WriteLine(command);
    }
}

public class Proga
{
    public static void Main(string[] args)
    {
        LiftControl control = new LiftControl();
        MoveUpCommand up = new MoveUpCommand(Elevator.Instance);
        MoveDownCommand down = new MoveDownCommand(Elevator.Instance);
        OpenDoorCommand open = new OpenDoorCommand(Elevator.Instance);
        CloseDoorCommand close = new CloseDoorCommand(Elevator.Instance);

        control.ExecuteCommand(up);
        control.ExecuteCommand(open);
        control.ExecuteCommand(close);
        control.ExecuteCommand(down);

        control.UndoLastCommand();
        control.UndoLastCommand();
    }
}
// Классы из лабораторной работы №1
public sealed class Elevator
{
    private static Elevator _instance;
    public int CurrentFloor { get; private set; }

    private Elevator() { CurrentFloor = 1; } // Лифт стартует с первого этажа

    public static Elevator Instance
    {
        get
        {
            if (_instance == null)
            {

                if (_instance == null)
                {
                    _instance = new Elevator();
                }
            }
            return _instance;
        }
    }
    public void Floor(int Number,string direction)
    {
        Console.WriteLine($"Лифт начал движение с этажа {CurrentFloor}...{direction}");
        CurrentFloor = Number;
        Console.WriteLine($"Лифт прибыл на этаж {CurrentFloor}.");
    }
}