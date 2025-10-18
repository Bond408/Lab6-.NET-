using System;
using System.Collections.Generic;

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
        List<PassengerPlane> planes = new List<PassengerPlane>();

        while (true)
        {
            Console.WriteLine("\n--- Меню ---");
            Console.WriteLine("1. Добавить самолёт");
            Console.WriteLine("2. Удалить самолёт");
            Console.WriteLine("3. Показать все самолёты");
            Console.WriteLine("4. Очистить коллекцию");
            Console.WriteLine("5. Сортировать по вместимости");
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
                    planes.Add(plane);
                    Console.WriteLine("Самолёт добавлен.");
                    break;

                case "2":
                    Console.Write("Введите модель для удаления: ");
                    string model = Console.ReadLine();
                    planes.RemoveAll(p => p.Model == model);
                    Console.WriteLine("Удалено.");
                    break;

                case "3":
                    Console.WriteLine("\n--- Список самолётов ---");
                    if (planes.Count == 0)
                        Console.WriteLine("<пусто>");
                    else
                        foreach (var p in planes)
                            Console.WriteLine(p);
                    break;

                case "4":
                    planes.Clear();
                    Console.WriteLine("Коллекция очищена.");
                    break;

                case "5":
                    planes.Sort((x, y) => x.Capacity.CompareTo(y.Capacity));
                    Console.WriteLine("Отсортировано по вместимости.");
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
