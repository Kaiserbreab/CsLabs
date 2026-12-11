using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class Program
{
    private const string IndexPath = "index.json";
    private const string SavesDirectory = "saves";
    private const string BackupsDirectory = "backups";
    private const string DateFormat = "yyyy-MM-dd'T'HH:mm:ss";

    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        List<SaveEntry>? entries = LoadIndex(IndexPath);
        if (entries == null)
            return;

        while (true)
        {
            PrintMenu();
            string? input = Console.ReadLine();
            if (input == null)
                return;

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > 7)
            {
                Console.WriteLine("Введите номер от 1 до 7.");
                continue;
            }

            if (choice == 7)
                return;

            if (choice == 1)
            {
                Console.WriteLine($"Сохранений: {entries.Count}");
                foreach (SaveEntry entry in entries)
                    Console.WriteLine($"{entry.Name} — {entry.FileName}, изменено {entry.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
                continue;
            }

            Console.Write("Имя сохранения: ");
            string? name = Console.ReadLine();
            if (name == null)
                return;

            SaveEntry? selected = FindByName(entries, name.Trim());
            if (selected == null)
            {
                Console.WriteLine("Сохранение не найдено.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 2:
                        SaveData? save = LoadSave(SavesDirectory, selected);
                        if (save != null)
                            PrintSave(selected, save);
                        break;
                    case 3:
                        EditAndSave(entries, selected);
                        break;
                    case 4:
                        CreateBackup(SavesDirectory, BackupsDirectory, selected);
                        break;
                    case 5:
                        RestoreBackup(SavesDirectory, BackupsDirectory, selected);
                        break;
                    case 6:
                        DeleteSave(SavesDirectory, IndexPath, entries, selected);
                        break;
                }
            }
            catch (Exception error)
            {
                Console.WriteLine($"Не удалось завершить действие с «{selected.Name}»: {error.Message}");
            }
        }
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        try
        {
            string json = File.ReadAllText(indexPath);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            if (entries == null)
                throw new JsonException("Ожидался массив сохранений.");

            foreach (SaveEntry entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.Name) ||
                    !IsFileName(entry.FileName))
                {
                    throw new JsonException("У каждой записи должны быть имя и имя файла в каталоге saves.");
                }
            }
            return entries;
        }
        catch (Exception error)
        {
            Console.WriteLine($"Не удалось прочитать индекс «{indexPath}»: {error.Message}");
            return null;
        }
    }

    private static bool IsFileName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name != "." && name != ".." &&
            name.IndexOfAny(new[] { '/', '\\', ':' }) == -1;
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        try
        {
            string json = File.ReadAllText(path);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null)
                throw new JsonException("Ожидался объект с игровыми данными.");
            return save;
        }
        catch (Exception error)
        {
            Console.WriteLine($"Не удалось прочитать сохранение «{entry.Name}» из «{path}»: {error.Message}");
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine($"Сохранение: {entry.Name}");
        Console.WriteLine($"Персонаж: {save.Character}");
        Console.WriteLine($"Карта: {save.Map}");
        Console.WriteLine($"Координаты: ({save.Position.X}, {save.Position.Y})");
        Console.WriteLine($"Здоровье: {save.Health}");
        Console.WriteLine($"Инвентарь: {string.Join(", ", save.Inventory)}");
    }

    public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
                return entry;
        }
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        WriteJson(Path.Combine(savesDirectory, entry.FileName), json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings { DateFormatString = DateFormat };
        string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
        WriteJson(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(backupsDirectory);
        string source = Path.Combine(savesDirectory, entry.FileName);
        string destination = Path.Combine(backupsDirectory, entry.FileName);
        File.Copy(source, destination, overwrite: true);
        Console.WriteLine("Резервная копия создана.");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string source = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(source))
        {
            Console.WriteLine("Резервная копия отсутствует.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string destination = Path.Combine(savesDirectory, entry.FileName);
        File.Copy(source, destination, overwrite: true);
        Console.WriteLine("Сохранение восстановлено.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        int index = entries.IndexOf(entry);
        if (index < 0)
            return;

        string path = Path.Combine(savesDirectory, entry.FileName);
        bool fileExists = File.Exists(path);
        if (!fileExists)
            Console.WriteLine("Файл сохранения отсутствует. Удаляем запись из индекса.");

        string pendingPath = path + "." + Guid.NewGuid() + ".tmp";
        if (fileExists)
            File.Move(path, pendingPath);

        entries.RemoveAt(index);
        try
        {
            SaveIndex(indexPath, entries);
        }
        catch
        {
            entries.Insert(index, entry);
            if (fileExists)
                File.Move(pendingPath, path);
            throw;
        }

        if (fileExists)
            File.Delete(pendingPath);
        Console.WriteLine("Запись удалена.");
    }

    private static void EditAndSave(List<SaveEntry> entries, SaveEntry entry)
    {
        SaveData? save = LoadSave(SavesDirectory, entry);
        if (save == null)
            return;

        string previousJson = JsonConvert.SerializeObject(save, Formatting.Indented);
        PrintSave(entry, save);
        Console.WriteLine("Enter оставляет текущее значение.");
        Console.Write("Новая карта: ");
        string? map = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(map))
            save.Map = map;
        save.Position.X = ReadNumber("Новая координата X", save.Position.X);
        save.Position.Y = ReadNumber("Новая координата Y", save.Position.Y);
        save.Health = ReadNumber("Новое здоровье", save.Health);

        Console.Write("Новый инвентарь через запятую (дефис очищает список): ");
        string? inventory = Console.ReadLine()?.Trim();
        if (inventory == null)
            return;
        if (inventory == "-")
            save.Inventory.Clear();
        else if (inventory != "")
            save.Inventory = new List<string>(
                inventory.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        DateTime previousTime = entry.UpdatedAt;
        SaveGame(SavesDirectory, entry, save);
        entry.UpdatedAt = DateTime.Now;
        try
        {
            SaveIndex(IndexPath, entries);
        }
        catch
        {
            entry.UpdatedAt = previousTime;
            WriteJson(Path.Combine(SavesDirectory, entry.FileName), previousJson);
            throw;
        }
        Console.WriteLine("Сохранение и индекс обновлены.");
    }

    private static int ReadNumber(string label, int current)
    {
        while (true)
        {
            Console.Write($"{label} ({current}): ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                return current;
            if (int.TryParse(input, out int number))
                return number;
            Console.WriteLine("Нужно целое число.");
        }
    }

    private static void WriteJson(string path, string json)
    {
        string temporaryPath = path + "." + Guid.NewGuid() + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Показать список сохранений");
        Console.WriteLine("2. Посмотреть данные сохранения");
        Console.WriteLine("3. Изменить данные персонажа");
        Console.WriteLine("4. Создать резервную копию");
        Console.WriteLine("5. Восстановить резервную копию");
        Console.WriteLine("6. Удалить сохранение");
        Console.WriteLine("7. Выйти");
        Console.Write("Ваш выбор: ");
    }
}
