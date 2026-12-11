using System;
using System.Diagnostics;
using System.IO;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        string path = Path.Combine(AppContext.BaseDirectory, "players.csv");
        GameServer server;
        try
        {
            server = GameServer.Load(path);
        }
        catch (Exception error)
        {
            Console.WriteLine($"Не удалось загрузить игроков. {error.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1 — Подключить, 2 — Отключить, 3 — Список игроков");
            Console.WriteLine("4 — Найти, 5 — Изменить характеристики, 6 — Профиль");
            Console.WriteLine("7 — Сравнить скорость поиска, 0 — Выход");
            string? input = Console.ReadLine();
            if (input == null || input == "0")
            {
                return;
            }
            if (!int.TryParse(input, out int command) || command < 1 || command > 7)
            {
                Console.WriteLine("Выберите пункт меню.");
                continue;
            }
            if (command == 3)
            {
                foreach (Player entry in server.Players)
                {
                    Console.WriteLine(entry);
                }
                continue;
            }

            Console.Write("Логин: ");
            string login = (Console.ReadLine() ?? "").Trim();
            if (login.Length == 0)
            {
                Console.WriteLine("Введите непустой логин.");
                continue;
            }

            if (command == 1)
            {
                Console.WriteLine(server.Connect(login) ? "Игрок подключён." : "Игрок уже в сети.");
                continue;
            }

            Player? player = server.FindByLogin(login);
            if (player == null)
            {
                Console.WriteLine("Игрок не найден.");
                continue;
            }

            switch (command)
            {
                case 2:
                    player.SetOnline(false);
                    Console.WriteLine("Игрок отключён.");
                    break;
                case 4:
                    Console.WriteLine($"Игрок найден: {player.Login}");
                    break;
                case 5:
                    ChangeStats(player);
                    break;
                case 6:
                    Console.WriteLine(player);
                    break;
                case 7:
                    MeasureSearch(server, login);
                    break;
            }
        }
    }

    private static void ChangeStats(Player player)
    {
        Console.Write("Новый уровень: ");
        string? levelText = Console.ReadLine();
        Console.Write("Новое здоровье: ");
        string? healthText = Console.ReadLine();
        if (!int.TryParse(levelText, out int level) || level < 1 ||
            !int.TryParse(healthText, out int health) || health < 0)
        {
            Console.WriteLine("Уровень должен быть положительным, здоровье — неотрицательным.");
            return;
        }

        player.ChangeStats(level, health);
        Console.WriteLine(player);
    }

    private static void MeasureSearch(GameServer server, string login)
    {
        const int repeats = 100000;
        server.FindInList(login);
        server.FindByLogin(login);

        Stopwatch timer = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
        {
            server.FindInList(login);
        }
        timer.Stop();
        double listTime = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        for (int i = 0; i < repeats; i++)
        {
            server.FindByLogin(login);
        }
        timer.Stop();

        Console.WriteLine($"Игроков: {server.Players.Count}. Повторов поиска: {repeats}.");
        Console.WriteLine($"Список: {listTime:F3} мс. Словарь: {timer.Elapsed.TotalMilliseconds:F3} мс.");
    }
}
