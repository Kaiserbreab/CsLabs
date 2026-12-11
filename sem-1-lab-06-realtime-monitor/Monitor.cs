using System;

public static class Monitor
{
    public const int HistorySize = 20;

    public static void AddMeasurement(int[] history, int value)
    {
        for (int i = 1; i < history.Length; i++)
            history[i - 1] = history[i];
        history[history.Length - 1] = value;
    }

    public static string RenderGraph(int[] history)
    {
        if (history.Length == 0)
            return new string('.', HistorySize);

        int value = Math.Clamp(history[history.Length - 1], 0, 100);
        int filled = (int)Math.Round(value * HistorySize / 100.0, MidpointRounding.AwayFromZero);
        return new string('#', filled) + new string('.', HistorySize - filled);
    }

    public static string RenderHistoryRow(int[] history, int count, int threshold)
    {
        char[] row = new char[HistorySize];
        int firstReading = HistorySize - count;
        for (int i = 0; i < row.Length; i++)
        {
            if (i >= firstReading && history[i] >= threshold)
                row[i] = '#';
            else
                row[i] = '.';
        }
        return new string(row);
    }
}
