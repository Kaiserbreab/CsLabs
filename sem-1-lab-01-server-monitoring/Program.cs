using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Название сервера: ");
        string serverName = Console.ReadLine() ?? "";

        Console.Write("Сколько игроков на сервере? ");
        if (!int.TryParse(Console.ReadLine(), out int players) || players < 0)
        {
            Console.WriteLine("Введите целое неотрицательное число игроков.");
            return;
        }

        Console.Write("Сколько игроков вмещает сервер? ");
        if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity <= 0 || players > capacity)
        {
            Console.WriteLine("Вместимость должна быть больше нуля и не меньше числа игроков.");
            return;
        }

        int freeSlots = capacity - players;
        double loadPercent = (double)players / capacity * 100;

        Console.WriteLine();
        Console.WriteLine($"Сводка по серверу {serverName}");
        Console.WriteLine($"Игроков: {players} из {capacity}");
        Console.WriteLine($"Свободных мест: {freeSlots}");
        Console.WriteLine($"Заполненность: {loadPercent:F1}%");
    }
}

