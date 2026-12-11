using System;
using System.Collections.Generic;
using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name", Required = Required.Always)]
    public string Name { get; set; } = "";

    [JsonProperty("file", Required = Required.Always)]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt", Required = Required.Always)]
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    [JsonProperty("x", Required = Required.Always)]
    public int X { get; set; }

    [JsonProperty("y", Required = Required.Always)]
    public int Y { get; set; }
}

public class SaveData
{
    [JsonProperty("character", Required = Required.Always)]
    public string Character { get; set; } = "";

    [JsonProperty("map", Required = Required.Always)]
    public string Map { get; set; } = "";

    [JsonProperty("position", Required = Required.Always)]
    public Position Position { get; set; } = new Position();

    [JsonProperty("health", Required = Required.Always)]
    public int Health { get; set; }

    [JsonProperty("inventory", Required = Required.Always)]
    public List<string> Inventory { get; set; } = new List<string>();
}
