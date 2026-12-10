using System;
using System.Globalization;
using System.IO;
using System.Text;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл event_server.log не найден.");
            return;
        }

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine(BuildReport(lines));
    }

    public static string BuildReport(string[] lines)
    {
        const string startText = "Событие началось: ";
        const string winnerText = " объявлены победителями события";
        const string consolationText = " получили утешительную награду: ";
        string[] separators = { " [", "][", "] " };

        int start = -1;
        int end = -1;
        string eventName = "";
        DateTime date = DateTime.MinValue;
        string winner = "";
        string consolation = "не указана";
        int warnings = 0;
        int errors = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(separators, 4, StringSplitOptions.None);
            if (parts.Length != 4)
                continue;

            string message = parts[3];
            if (start == -1)
            {
                if (!message.StartsWith(startText))
                    continue;

                if (!DateTime.TryParseExact(parts[0], "yyyy-MM-dd HH:mm:ss.fff",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    return "Не удалось прочитать дату начала события.";

                start = i;
                eventName = message.Substring(startText.Length);
            }

            if (parts[1] == "Warning")
                warnings++;
            if (parts[1] == "Error")
                errors++;

            if (parts[2] == "Reward")
            {
                int winnerEnd = message.IndexOf(winnerText);
                if (winnerEnd > 0)
                    winner = message.Substring(0, winnerEnd);

                int clanEnd = message.IndexOf(consolationText);
                if (clanEnd > 0)
                {
                    string clan = message.Substring(0, clanEnd);
                    string reward = message.Substring(clanEnd + consolationText.Length);
                    consolation = FormatClanName(clan) + ": " + reward.Replace(" очков события", " очков");
                }
            }

            if (message == $"Событие \"{eventName}\" закрыто")
            {
                end = i;
                break;
            }
        }

        if (start == -1)
            return "В журнале нет строки о начале события.";
        if (end == -1)
            return "В журнале нет строки о закрытии события.";

        string winnerPoints = "не указаны";
        string item = "не указан";
        if (winner != "")
        {
            string pointsStart = winner + " получили ";
            string itemStart = winner + " получили ивентовый предмет: ";

            // Награды могут записать раньше, чем объявят победителя.
            for (int i = start; i <= end; i++)
            {
                string[] parts = lines[i].Split(separators, 4, StringSplitOptions.None);
                if (parts.Length != 4)
                    continue;

                string message = parts[3];
                if (parts[2] == "Reward" && message.StartsWith(pointsStart) && message.EndsWith(" очков события"))
                {
                    string score = message.Substring(pointsStart.Length).Replace(" очков события", "");
                    if (int.TryParse(score, out int points))
                        winnerPoints = points.ToString();
                }

                if (parts[2] == "Loot" && message.StartsWith(itemStart))
                    item = message.Substring(itemStart.Length);
            }
        }

        if (winner == "")
            winner = "не указан";

        return $"# Итоги события: {eventName}\n\n"
            + $"Дата: {date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}\n"
            + $"Победитель: {winner}\n"
            + $"Очки победителя: {winnerPoints}\n"
            + $"Ивентовый предмет: {item}\n"
            + $"Утешительная награда {consolation}\n"
            + $"Предупреждений во время события: {warnings}\n"
            + $"Ошибок во время события: {errors}";
    }

    static string FormatClanName(string clan)
    {
        string[] words = clan.Split(' ');
        if (words.Length == 2 && words[0].EndsWith("ые") && words[1].EndsWith("ки"))
            return words[0].Substring(0, words[0].Length - 2) + "ых "
                + words[1].Substring(0, words[1].Length - 1) + "ов";

        return clan;
    }
}
