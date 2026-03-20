using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

public static class JsonFileHelper
{
    private static readonly string FilePath = "cars.json";
    public static List<T> ReadCarsFromJson<T>() where T : class
    {
        using StreamReader file = File.OpenText(FilePath);
        using JsonTextReader jsonReader = new JsonTextReader(file);
        JsonSerializer serializer = new JsonSerializer();
        var result = serializer.Deserialize<List<T>>(jsonReader);
        return result ?? new List<T>();
    }

    public static void WriteCarsToJson<T>(List<T> data)
    {
        using StreamWriter file = File.CreateText(FilePath);
        JsonSerializer serializer = new JsonSerializer();
        serializer.Serialize(file, data);
    }
}