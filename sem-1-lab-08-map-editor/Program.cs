using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Map map;
        try
        {
            map = Map.Load(Path.Combine(AppContext.BaseDirectory, "map.txt"));
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось загрузить карту. {exception.Message}");
            return;
        }

        List<MapSnapshot> snapshots = new List<MapSnapshot>();
        while (true)
        {
            Console.WriteLine("\n1 — показать карту\n2 — изменить клетку\n3 — разместить или переместить игрока");
            Console.WriteLine("4 — создать снимок\n5 — восстановить снимок\n6 — создать новую карту\n0 — выход");
            string? command = Console.ReadLine();
            if (command == null || command == "0")
                return;

            try
            {
                switch (command)
                {
                    case "1":
                        map.Print();
                        break;
                    case "2":
                        Position position = ReadPosition();
                        int type = ReadNumber("1 — земля, 2 — стена, 3 — вода, 4 — лава. Тип: ");
                        if (type < 1 || type > 4)
                            throw new ArgumentException("Выберите номер типа от 1 до 4.");
                        map.SetCell(position, (CellType)(type - 1));
                        break;
                    case "3":
                        map.MovePlayer(ReadPosition());
                        Console.WriteLine($"Игрок находится в ({map.Player.Position.X}, {map.Player.Position.Y}).");
                        break;
                    case "4":
                        snapshots.Add(map.CreateSnapshot());
                        Console.WriteLine($"Снимок {snapshots.Count} сохранён.");
                        break;
                    case "5":
                        if (snapshots.Count == 0)
                            throw new InvalidOperationException("Сначала создайте снимок.");
                        int number = ReadNumber($"Номер снимка (1–{snapshots.Count}): ");
                        if (number < 1 || number > snapshots.Count)
                            throw new ArgumentException("Снимка с таким номером нет.");
                        map.Restore(snapshots[number - 1]);
                        Console.WriteLine($"Снимок {number} восстановлен.");
                        break;
                    case "6":
                        int width = ReadNumber("Ширина: ");
                        int height = ReadNumber("Высота: ");
                        map = new Map(width, height);
                        Console.WriteLine("Новая карта создана.");
                        break;
                    default:
                        Console.WriteLine("Такой команды нет.");
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }

    private static Position ReadPosition()
    {
        int x = ReadNumber("X (отсчёт с нуля): ");
        int y = ReadNumber("Y (отсчёт с нуля): ");
        return new Position(x, y);
    }

    private static int ReadNumber(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int number))
            throw new FormatException("Требуется целое число.");
        return number;
    }
}
