using System.Text;

namespace GuessNumber2;

public class Settings
{
    public string Language { get; set; } = "PL";
    public bool AskBetMode { get; set; } = true;

    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "settings.txt");

    public static Settings Load()
    {
        var settings = new Settings();
        if (!File.Exists(FilePath)) return settings;

        foreach (var line in File.ReadAllLines(FilePath))
        {
            var parts = line.Split('=', 2);
            if (parts.Length != 2) continue;

            if (parts[0] == "Language" && (parts[1] == "PL" || parts[1] == "EN"))
                settings.Language = parts[1];
            if (parts[0] == "AskBetMode")
                settings.AskBetMode = parts[1] == "1";
        }

        return settings;
    }

    public void Save()
    {
        var text = new StringBuilder();
        text.AppendLine($"Language={Language}");
        text.AppendLine($"AskBetMode={(AskBetMode ? 1 : 0)}");
        File.WriteAllText(FilePath, text.ToString());
    }
}
