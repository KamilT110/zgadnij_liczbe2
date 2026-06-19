namespace GuessNumber2;

public class HallOfFameService
{
    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "halloffame.txt");

    public List<HallOfFameEntry> Load()
    {
        var result = new List<HallOfFameEntry>();
        if (!File.Exists(FilePath)) return result;

        foreach (var line in File.ReadAllLines(FilePath))
        {
            var parts = line.Split('|');
            if (parts.Length != 4) continue;
            if (!int.TryParse(parts[2], out var attempts)) continue;
            if (!int.TryParse(parts[3], out var seconds)) continue;

            result.Add(new HallOfFameEntry
            {
                Name = parts[0],
                Difficulty = parts[1],
                Attempts = attempts,
                Seconds = seconds
            });
        }

        return result;
    }

    public void Save(List<HallOfFameEntry> entries)
    {
        var lines = entries.Select(e => $"{e.Name}|{e.Difficulty}|{e.Attempts}|{e.Seconds}");
        File.WriteAllLines(FilePath, lines);
    }

    public void Add(HallOfFameEntry entry)
    {
        var entries = Load();
        entries.Add(entry);
        entries = entries
            .OrderBy(e => e.Attempts)
            .ThenBy(e => e.Seconds)
            .ToList();
        Save(entries);
    }

    public void Clear()
    {
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }

    public bool HasAny() => File.Exists(FilePath) && new FileInfo(FilePath).Length > 0;
}
