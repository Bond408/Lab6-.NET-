using System;
using System.Collections.Generic;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
    {
        return $"{Name}, {Age} лет";
    }

    public override bool Equals(object obj)
    {
        if (obj is Person other)
            return Name == other.Name && Age == other.Age;
        return false;
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode() ^ Age.GetHashCode();
    }
}

interface ICollectionManager<T>
{
    void Add(T item);
    void Remove(T item);
    void ShowAll();
    void Clear();
}

class ListManager<T> : ICollectionManager<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
        Console.WriteLine("Элемент добавлен.");
    }

    public void Remove(T item)
    {
        if (items.Remove(item))
            Console.WriteLine("Элемент удалён.");
        else
            Console.WriteLine("Элемент не найден.");
    }

    public void ShowAll()
    {
        Console.WriteLine("Содержимое коллекции:");
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
        if (items.Count == 0)
            Console.WriteLine("<пусто>");
    }

    public void Clear()
    {
        items.Clear();
        Console.WriteLine("Коллекция очищена.");
    }
}

class Program
{
    static void Main()
    {
        ListManager<Person> people = new ListManager<Person>();

        while (true)
        {
            Console.WriteLine("\n--- Меню ---");
            Console.WriteLine("1. Добавить человека");
            Console.WriteLine("2. Удалить человека");
            Console.WriteLine("3. Показать всех");
            Console.WriteLine("4. Очистить коллекцию");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Имя: ");
                    string name = Console.ReadLine();
                    Console.Write("Возраст: ");
                    int age = int.Parse(Console.ReadLine());
                    people.Add(new Person { Name = name, Age = age });
                    break;
                case "2":
                    Console.Write("Имя: ");
                    string delName = Console.ReadLine();
                    Console.Write("Возраст: ");
                    int delAge = int.Parse(Console.ReadLine());
                    people.Remove(new Person { Name = delName, Age = delAge });
                    break;
                case "3":
                    people.ShowAll();
                    break;
                case "4":
                    people.Clear();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
}
