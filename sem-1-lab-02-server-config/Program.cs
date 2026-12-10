using System;
using System.Text;

public class Program
{
    public static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Максимальное количество игроков: ");
        if (!int.TryParse(Console.ReadLine(), out int maxPlayers))
        {
            Console.WriteLine("Введите целое число игроков.");
            return;
        }

        Console.Write("Оперативная память в ГБ: ");
        if (!int.TryParse(Console.ReadLine(), out int memory))
        {
            Console.WriteLine("Введите целое число гигабайт.");
            return;
        }

        Console.Write("Сервер публичный? (да/нет): ");
        string publicAnswer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        Console.Write("У сервера есть пароль? (да/нет): ");
        string passwordAnswer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if ((publicAnswer != "да" && publicAnswer != "нет")
            || (passwordAnswer != "да" && passwordAnswer != "нет"))
        {
            Console.WriteLine("Введите да или нет.");
            return;
        }

        bool isPublic = publicAnswer == "да";
        bool hasPassword = passwordAnswer == "да";
        Console.WriteLine(CheckConfiguration(maxPlayers, memory, isPublic, hasPassword));
    }

    public static string CheckConfiguration(int maxPlayers, int memory, bool isPublic, bool hasPassword)
    {
        if (maxPlayers <= 0)
            return "Запуск невозможен: количество игроков должно быть больше нуля.";
        if (memory < 2)
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";
        if (isPublic && hasPassword)
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        if (maxPlayers > 100 && memory < 8)
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";

        return "Сервер готов к запуску.";
    }
}
