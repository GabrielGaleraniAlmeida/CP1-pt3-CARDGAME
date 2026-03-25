using System.Text.Json;
using CardGame.Domain.Models;

namespace CardGame.Domain.Services;

public static class MatchPersistence
{
    public static void SaveToFile(GameMatch match, string fileName)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(match, options);
        File.WriteAllText(fileName, json);
    }

    public static GameMatch? LoadFromFile(string fileName)
    {
        if (!File.Exists(fileName)) return null;
        string json = File.ReadAllText(fileName);
        return JsonSerializer.Deserialize<GameMatch>(json);
    }
}