using System;
using System.Collections.Generic;
using System.IO;

public class Character
{
    private readonly string _name;
    private readonly int _maxHealth;
    private readonly List<string> _items = new List<string>();

    public string Name => _name;
    public int MaxHealth => _maxHealth;
    public string CharacterClass { get; }
    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; }
    public int Defense { get; }
    public IReadOnlyList<string> Inventory => _items.AsReadOnly();

    public Character(string name, int maxHealth)
        : this(name, "Adventurer", maxHealth, 1, 0, 0, 0, 0)
    {
    }

    public Character(string name, string characterClass, int maxHealth, int level,
        int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа обязательно.", nameof(name));
        if (string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException("Класс персонажа обязателен.", nameof(characterClass));
        if (maxHealth <= 0 || level <= 0)
            throw new ArgumentException("Максимум здоровья и уровень должны быть положительными.");
        if (experience < 0 || gold < 0 || strength < 0 || defense < 0)
            throw new ArgumentException("Опыт, золото, сила и защита должны быть неотрицательными.");

        _name = name.Trim();
        _maxHealth = maxHealth;
        CharacterClass = characterClass.Trim();
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public static Character Load(string path)
    {
        string[] fields = File.ReadAllText(path).Trim().Split('|');
        if (fields.Length != 8)
            throw new FormatException("Ожидается строка name|class|maxHealth|level|experience|gold|strength|defense.");

        int[] stats = new int[6];
        for (int i = 0; i < stats.Length; i++)
        {
            if (!int.TryParse(fields[i + 2], out stats[i]))
                throw new FormatException($"В поле {i + 3} ожидается целое число.");
        }

        return new Character(fields[0], fields[1], stats[0], stats[1], stats[2], stats[3], stats[4], stats[5]);
    }

    public void TakeDamage(int amount)
    {
        CheckAmount(amount);
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        CheckAmount(amount);
        Health += Math.Min(amount, MaxHealth - Health);
    }

    public void GainExperience(int amount)
    {
        CheckAmount(amount);
        Experience = checked(Experience + amount);
    }

    public void LevelUp()
    {
        Level = checked(Level + 1);
    }

    public void AddGold(int amount)
    {
        CheckAmount(amount);
        Gold = checked(Gold + amount);
    }

    public void SpendGold(int amount)
    {
        CheckAmount(amount);
        if (amount > Gold)
            throw new InvalidOperationException("Недостаточно золота.");

        Gold -= amount;
    }

    public void AddItem(string? item)
    {
        string name = (item ?? "").Trim();
        if (name == "" || _items.Contains(name))
            throw new InvalidOperationException("Введите название нового предмета.");

        _items.Add(name);
    }

    public void RemoveItem(string? item)
    {
        if (string.IsNullOrWhiteSpace(item) || !_items.Remove(item.Trim()))
            throw new InvalidOperationException("Такого предмета нет в инвентаре.");
    }

    private static void CheckAmount(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество должно быть неотрицательным.");
    }
}
