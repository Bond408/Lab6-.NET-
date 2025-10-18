using System;
using System.Collections;

class PassengerPlane
{
    public string Model { get; set; }
    public int Capacity { get; set; }
    public double Range { get; set; }

    public override string ToString()
    {
        return $"Модель: {Model}, Вместимость: {Capacity}, Дальность: {Range} км";
    }
}

class Program
{
    static void Main()
    {
        SortedList planes = new SortedList();

        while (true)
        {
            Console.WriteLine("\n--- Меню ---");
            Console.WriteLine("1. Добавить самолёт");
            Console.WriteLine("2. Удалить самолёт");
            Console.WriteLine("3. Показать все самолёты");
            Console.WriteLine("4. Найти самолёт по модели");
            Console.WriteLine("5. Очистить коллекцию");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    PassengerPlane plane = new PassengerPlane();
                    Console.Write("Введите модель: ");
                    plane.Model = Console.ReadLine();

                    Console.Write("Введите вместимость: ");
                    plane.Capacity = int.Parse(Console.ReadLine());

                    Console.Write("Введите дальность (км): ");
                    plane.Range = double.Parse(Console.ReadLine());

                 
                    if (!planes.ContainsKey(plane.Model))
                    {
                        planes.Add(plane.Model, plane);
                        Console.WriteLine("Самолёт добавлен.");
                    }
                    else
                    {
                        Console.WriteLine("Самолёт с такой моделью уже есть!");
                    }
                    break;

                case "2":
                    Console.Write("Введите модель для удаления: ");
                    string delModel = Console.ReadLine();
                    if (planes.ContainsKey(delModel))
                    {
                        planes.Remove(delModel);
                        Console.WriteLine("Самолёт удалён.");
                    }
                    else
                    {
                        Console.WriteLine("Самолёт не найден.");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- Список самолётов (отсортирован по модели) ---");
                    if (planes.Count == 0)
                        Console.WriteLine("<пусто>");
                    else
                        foreach (DictionaryEntry entry in planes)
                            Console.WriteLine(entry.Value);
                    break;

                case "4":
                    Console.Write("Введите модель для поиска: ");
                    string findModel = Console.ReadLine();
                    if (planes.ContainsKey(findModel))
                        Console.WriteLine(planes[findModel]);
                    else
                        Console.WriteLine("Самолёт не найден.");
                    break;

                case "5":
                    planes.Clear();
                    Console.WriteLine("Коллекция очищена.");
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
