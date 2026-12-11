using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public class Program
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
            string[] lines = File.ReadAllLines(path);
            LogEntry[] entries = ParseLog(lines);

            Console.WriteLine($"Записей в журнале: {entries.Length}");
            Console.WriteLine(GetServerStatus(entries));
            Console.WriteLine($"Info: {CountByLevel(entries, "Info")}");
            Console.WriteLine($"Warning: {CountByLevel(entries, "Warning")}");
            Console.WriteLine($"Error: {CountByLevel(entries, "Error")}");
            Console.WriteLine($"Fatal: {CountByLevel(entries, "Fatal")}");

            DateTime maintenanceDate = new DateTime(2026, 9, 2);
            LogEntry[] maintenance = FilterByDate(entries, maintenanceDate);
            Console.WriteLine($"Записей за 02.09.2026: {maintenance.Length}");
            Console.WriteLine($"Записей категории Combat: {FilterByCategory(entries, "Combat").Length}");
            Console.WriteLine($"Сообщений со словами «сердце эмберфанга»: {Search(entries, "сердце эмберфанга").Length}");

            LogEntry[] failures = FilterByLevel(entries, "Fatal");
            foreach (LogEntry entry in failures)
                Console.WriteLine(FormatEntry(entry));

            if (args.Length == 1 && args[0] == "--export")
            {
                ExportFiltered("events-2026-09-02.log", maintenance);
                Console.WriteLine("Записи за 02.09.2026 сохранены в events-2026-09-02.log.");
            }
        }
        catch (Exception error)
        {
            Console.WriteLine($"Ошибка обработки журнала: {error.Message}");
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        string[] separators = { " [", "][", "] " };
        LogEntry[] entries = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(separators, 4, StringSplitOptions.None);
            if (parts.Length != 4 || parts[1] == "" || parts[2] == "" ||
                !DateTime.TryParseExact(parts[0], TimestampFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
            {
                throw new FormatException($"Строка {i + 1} не соответствует формату журнала.");
            }

            entries[i] = new LogEntry
            {
                Timestamp = timestamp,
                Level = parts[1],
                Category = parts[2],
                Message = parts[3]
            };
        }
        return entries;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Timestamp.Date == date.Date)
                result.Add(entry);
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == level)
                result.Add(entry);
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Category == category)
                result.Add(entry);
        }
        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase))
                result.Add(entry);
        }
        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == level)
                count++;
        }
        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasErrors = false;
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == "Fatal" && entry.Category == "Server")
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";

            if (entry.Level == "Error" || entry.Level == "Fatal")
                hasErrors = true;
        }

        if (hasErrors)
            return "Есть ошибки: требуется проверка";

        return "Сервер работает штатно";
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        string[] lines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++)
            lines[i] = FormatEntry(entries[i]);
        File.WriteAllLines(path, lines);
    }

    private static string FormatEntry(LogEntry entry)
    {
        string timestamp = entry.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
        return $"{timestamp} [{entry.Level}][{entry.Category}] {entry.Message}";
    }
}
