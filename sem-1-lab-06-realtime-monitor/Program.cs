using System;
using System.IO;
using System.Text;

public class Program
{
    private static readonly int[] cpuHistory = new int[Monitor.HistorySize];
    private static readonly int[] ramHistory = new int[Monitor.HistorySize];
    private static readonly int[] temperatureHistory = new int[Monitor.HistorySize];
    private static int count;

    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Length == 1 && args[0] == "--file")
        {
            RunFromFile();
            return;
        }

        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
        monitor.DataReceived -= OnDataReceived;
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void RunFromFile()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "measurements.txt");
        try
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] fields = lines[i].Split('|');
                if (fields.Length != 3 ||
                    !int.TryParse(fields[0], out int cpu) ||
                    !int.TryParse(fields[1], out int ram) ||
                    !int.TryParse(fields[2], out int temperature))
                {
                    Console.WriteLine($"Строка {i + 1} пропущена: ожидаются три числа через |.");
                    continue;
                }
                AddReading(cpu, ram, temperature);
            }

            if (count == 0)
                Console.WriteLine("В файле нет измерений.");
            else
                PrintDashboard();
        }
        catch (Exception error)
        {
            Console.WriteLine($"Не удалось прочитать измерения: {error.Message}");
        }
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        AddReading(Round(cpu), Round(ram), Round(temperature));
        if (!Console.IsOutputRedirected)
            Console.Clear();

        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        PrintDashboard();
    }

    private static int Round(double value)
    {
        return (int)Math.Round(value, MidpointRounding.AwayFromZero);
    }

    private static void AddReading(int cpu, int ram, int temperature)
    {
        Monitor.AddMeasurement(cpuHistory, cpu);
        Monitor.AddMeasurement(ramHistory, ram);
        Monitor.AddMeasurement(temperatureHistory, temperature);
        if (count < Monitor.HistorySize)
            count++;
    }

    private static void PrintDashboard()
    {
        int last = Monitor.HistorySize - 1;
        Console.WriteLine($"CPU {cpuHistory[last],3}%  {Monitor.RenderGraph(cpuHistory)}");
        Console.WriteLine($"RAM {ramHistory[last],3}%  {Monitor.RenderGraph(ramHistory)}");
        Console.WriteLine($"Темп. {temperatureHistory[last],3} °C  {Monitor.RenderGraph(temperatureHistory)}");

        Console.WriteLine();
        Console.WriteLine($"Последние измерения ({count}/{Monitor.HistorySize}), новые справа");
        Console.WriteLine($"{"Уровень",-8} {"CPU, %",-20} {"RAM, %",-20} {"Температура, °C",-20}");
        for (int threshold = 100; threshold >= 10; threshold -= 10)
        {
            string cpu = Monitor.RenderHistoryRow(cpuHistory, count, threshold);
            string ram = Monitor.RenderHistoryRow(ramHistory, count, threshold);
            string temperature = Monitor.RenderHistoryRow(temperatureHistory, count, threshold);
            Console.WriteLine($"{threshold,7}| {cpu} {ram} {temperature}");
        }
    }
}
