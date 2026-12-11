using System;
using System.Collections.Generic;
using System.IO;

public class GameServer
{
    private readonly List<Player> players = new List<Player>();
    private readonly Dictionary<string, Player> byLogin = new Dictionary<string, Player>();

    public IReadOnlyList<Player> Players => players.AsReadOnly();

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            string[] parts = line.Split('|');
            if (parts.Length != 4)
            {
                throw new FormatException($"В строке {lineNumber} должно быть четыре поля.");
            }

            string login = parts[0].Trim();
            int level = int.Parse(parts[1]);
            int health = int.Parse(parts[2]);
            bool isOnline = bool.Parse(parts[3]);
            Player player = new Player(login, level, health, isOnline);
            if (!server.Add(player))
            {
                throw new FormatException($"Логин повторяется в строке {lineNumber}.");
            }
        }

        return server;
    }

    public bool Connect(string login)
    {
        Player? player = FindByLogin(login);
        if (player == null)
        {
            return Add(new Player(login, 1, 100, true));
        }

        if (player.IsOnline)
        {
            return false;
        }

        player.SetOnline(true);
        return true;
    }

    public Player? FindByLogin(string login)
    {
        byLogin.TryGetValue(login, out Player? player);
        return player;
    }

    public Player? FindInList(string login)
    {
        foreach (Player player in players)
        {
            if (player.Login == login)
            {
                return player;
            }
        }

        return null;
    }

    private bool Add(Player player)
    {
        if (byLogin.ContainsKey(player.Login))
        {
            return false;
        }

        byLogin.Add(player.Login, player);
        players.Add(player);
        return true;
    }
}
