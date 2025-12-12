using System;
using System.Collections.Generic;

public class Memento
{
    public List<string> Items { get; private set; }

    public Memento(List<string> items)
    {
        Items = new List<string>(items); 
    }
}

// Класс Caretaker
public class Caretaker
{
    private Stack<Memento> history = new Stack<Memento>();

    public void Push(Memento state)
    {
        history.Push(state);
    }

    public Memento Pop()
    {
        if (history.Count == 0) return null;
        return history.Pop();
    }
}

// Корзина покупок
public class ShoppingCart
{
    public List<string> Items { get; set; } = new List<string>();

    public void AddItem(string item)
    {
        Items.Add(item);
    }
    public void RemoveItem(string item)
    {
        Items.Remove(item);
    }
  
    public Memento Save()
    {
        Console.WriteLine("Сохраняем состояние корзины.");
        return new Memento(Items);
    }

    // Восстанавливает состояние корзины
    public void Restore(Memento memento)
    {
        if (memento != null)
        {
            Items = memento.Items;
            Console.WriteLine("Восстанавливаем состояние корзины.");
        }
    }
}
public class Proga
{
    public static void Main(string[] args)
    {
        ShoppingCart cart = new ShoppingCart();
        Caretaker history = new Caretaker();

        cart.AddItem("Книга");
        history.Push(cart.Save());

        cart.AddItem("Ручка");
        history.Push(cart.Save());

        cart.AddItem("Яблоко");
        history.Push(cart.Save());

        cart.RemoveItem("Яблоко");
        Console.WriteLine($"Текущая корзина: {string.Join(", ", cart.Items)}");

        cart.Restore(history.Pop()); // Отмена удаления яблока
        Console.WriteLine($"Корзина после отмены: {string.Join(", ", cart.Items)}");

        cart.Restore(history.Pop()); // Отмена добавления яблока
        Console.WriteLine($"Корзина после второй отмены: {string.Join(", ", cart.Items)}");
    }
}