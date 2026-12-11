using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Character character;
        try
        {
            character = Character.Load(Path.Combine(AppContext.BaseDirectory, "character.txt"));
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось загрузить персонажа. {exception.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1 — персонаж\n2 — урон\n3 — лечение\n4 — получить опыт\n5 — получить золото");
            Console.WriteLine("6 — потратить золото\n7 — повысить уровень\n8 — добавить предмет\n9 — удалить предмет\n0 — выход");
            string? command = Console.ReadLine();
            if (command == null || command == "0")
                return;

            try
            {
                switch (command)
                {
                    case "1":
                        ShowCharacter(character);
                        break;
                    case "2":
                        character.TakeDamage(ReadAmount("Урон: "));
                        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                        break;
                    case "3":
                        character.Heal(ReadAmount("Лечение: "));
                        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                        break;
                    case "4":
                        character.GainExperience(ReadAmount("Полученный опыт: "));
                        Console.WriteLine($"Опыт: {character.Experience}");
                        break;
                    case "5":
                        character.AddGold(ReadAmount("Полученное золото: "));
                        Console.WriteLine($"Золото: {character.Gold}");
                        break;
                    case "6":
                        character.SpendGold(ReadAmount("Расход золота: "));
                        Console.WriteLine($"Золото: {character.Gold}");
                        break;
                    case "7":
                        character.LevelUp();
                        Console.WriteLine($"Уровень: {character.Level}");
                        break;
                    case "8":
                        character.AddItem(ReadItem());
                        Console.WriteLine("Предмет добавлен.");
                        break;
                    case "9":
                        character.RemoveItem(ReadItem());
                        Console.WriteLine("Предмет удалён.");
                        break;
                    default:
                        Console.WriteLine("Такой команды нет.");
                        break;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Число превысило допустимую границу.");
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }

    private static void ShowCharacter(Character character)
    {
        Console.WriteLine($"{character.Name}, класс {character.CharacterClass}");
        Console.WriteLine($"Уровень: {character.Level}, опыт: {character.Experience}");
        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}, золото: {character.Gold}");
        Console.WriteLine($"Сила: {character.Strength}, защита: {character.Defense}");
        if (character.Inventory.Count == 0)
            Console.WriteLine("Инвентарь пуст.");
        else
            Console.WriteLine($"Инвентарь: {string.Join(", ", character.Inventory)}");
    }

    private static int ReadAmount(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int amount))
            throw new FormatException("Требуется целое число.");
        return amount;
    }

    private static string ReadItem()
    {
        Console.Write("Название предмета: ");
        return Console.ReadLine() ?? "";
    }
}
