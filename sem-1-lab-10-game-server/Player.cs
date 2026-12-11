using System;

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Введите непустой логин.");
        }

        Login = login;
        ChangeStats(level, health);
        IsOnline = isOnline;
    }

    public void ChangeStats(int level, int health)
    {
        if (level < 1 || health < 0)
        {
            throw new ArgumentException("Уровень должен быть положительным, здоровье — неотрицательным.");
        }

        Level = level;
        Health = health;
    }

    public void SetOnline(bool isOnline)
    {
        IsOnline = isOnline;
    }

    public override string ToString()
    {
        string status = IsOnline ? "в сети" : "не в сети";
        return $"{Login} | уровень {Level} | здоровье {Health} | {status}";
    }
}
