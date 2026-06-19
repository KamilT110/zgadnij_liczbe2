namespace GuessNumber2;

public class App
{
    private readonly Settings _settings;
    private readonly HallOfFameService _hof;
    private readonly Game _game;

    public App()
    {
        _settings = Settings.Load();
        _hof = new HallOfFameService();
        _game = new Game();
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            ShowTitle();
            ShowMenu();

            var choice = Console.ReadLine();
            bool hasScores = _hof.HasAny();

           if (choice == "1")
    StartGame();
else if (choice == "2" && hasScores)
    ShowHallOfFame();
else if ((choice == "2" && !hasScores) || (choice == "3" && hasScores))
    ShowSettings();
else if ((hasScores && choice == "4") || (!hasScores && choice == "3"))
    return;
        }
    }

    private void StartGame()
    {
        Console.Clear();
        Console.WriteLine(_settings.Language == "EN" ? "Choose game mode:" : "Wybierz tryb gry:");
        Console.WriteLine("1. " + (_settings.Language == "EN" ? "Standard" : "Standardowa"));
        Console.WriteLine("2. " + (_settings.Language == "EN" ? "New game plus" : "Nowa gra plus"));
        Console.Write(" > ");
        var mode = Console.ReadLine();
        bool plusMode = mode == "2";

        Console.WriteLine();
        Console.WriteLine(_settings.Language == "EN" ? "Choose difficulty:" : "Wybierz poziom trudności:");
        Console.WriteLine("1. " + (_settings.Language == "EN" ? "Easy (1-50)" : "Łatwy (1-50)"));
        Console.WriteLine("2. " + (_settings.Language == "EN" ? "Medium (1-100)" : "Średni (1-100)"));
        Console.WriteLine("3. " + (_settings.Language == "EN" ? "Hard (1-250)" : "Trudny (1-250)"));
        Console.Write(" > ");
        var diffChoice = Console.ReadLine();
        var difficulty = diffChoice == "1" ? "E" : diffChoice == "2" ? "M" : "H";

        bool betMode = false;
        if (!plusMode && _settings.AskBetMode)
        {
            Console.WriteLine();
            Console.Write(_settings.Language == "EN" ? "Bet mode? (y/n): " : "Tryb zakładu? (t/n): ");
            var bet = (Console.ReadLine() ?? "").Trim().ToLower();
            betMode = bet.StartsWith("y") || bet.StartsWith("t");
        }

        var result = _game.Play(difficulty, plusMode, betMode, _settings.Language);
        if (result != null)
        {
            _hof.Add(result);
            Console.WriteLine();
            Console.WriteLine(_settings.Language == "EN"
                ? $"Saved to Hall of Fame: {result.Name}, tries: {result.Attempts}, time: {result.Seconds}s"
                : $"Zapisano w Hall of Fame: {result.Name}, prób: {result.Attempts}, czas: {result.Seconds}s");
        }

        Pause();
    }

    private void ShowHallOfFame()
    {
        while (true)
        {
            Console.Clear();
            var entries = _hof.Load();

            Console.WriteLine(_settings.Language == "EN" ? "Hall of Fame" : "Hall of Fame");
            Console.WriteLine("1. Easy");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. Hard");
            Console.WriteLine("0. " + (_settings.Language == "EN" ? "Back" : "Powrót"));
            Console.Write(" > ");
            var choice = Console.ReadLine();
            if (choice == "0") return;

            var diff = choice == "1" ? "E" : choice == "2" ? "M" : "H";
            var list = entries.Where(e => e.Difficulty == diff)
                .OrderBy(e => e.Attempts)
                .ThenBy(e => e.Seconds)
                .Take(5)
                .ToList();

            Console.WriteLine();
            if (list.Count == 0)
            {
                Console.WriteLine(_settings.Language == "EN" ? "No results yet." : "Brak wyników.");
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var e = list[i];
                    var mark = i < 5 ? "*" : " ";
                    Console.WriteLine($"{mark} {i + 1}. {e.Name} - {e.Attempts} tries - {e.Seconds}s");
                }
            }

            Pause();
        }
    }

    private void ShowSettings()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_settings.Language == "EN" ? "Settings" : "Ustawienia");
            Console.WriteLine($"1. Language: {_settings.Language}");
            Console.WriteLine($"2. Ask bet mode: {(_settings.AskBetMode ? (_settings.Language == "EN" ? "YES" : "TAK") : (_settings.Language == "EN" ? "NO" : "NIE"))}");
            Console.WriteLine("3. " + (_settings.Language == "EN" ? "Clear Hall of Fame" : "Wyczyść Hall of Fame"));
            Console.WriteLine("0. " + (_settings.Language == "EN" ? "Back" : "Powrót"));
            Console.Write(" > ");
            var choice = Console.ReadLine();

            if (choice == "0")
            {
                _settings.Save();
                return;
            }

            if (choice == "1")
            {
                _settings.Language = _settings.Language == "PL" ? "EN" : "PL";
                _settings.Save();
            }
            else if (choice == "2")
            {
                _settings.AskBetMode = !_settings.AskBetMode;
                _settings.Save();
            }
            else if (choice == "3")
            {
                Console.Write(_settings.Language == "EN"
                    ? "Delete all records? (y/n): "
                    : "Usunąć wszystkie rekordy? (t/n): ");
                var confirm = (Console.ReadLine() ?? "").Trim().ToLower();
                if (confirm.StartsWith("y") || confirm.StartsWith("t"))
                {
                    _hof.Clear();
                    Console.WriteLine(_settings.Language == "EN" ? "Cleared." : "Wyczyszczono.");
                    Pause();
                }
            }
        }
    }

    private void ShowTitle()
    {
        Console.WriteLine("=== Zgadnij liczbę 2 ===");
        
          
        Console.WriteLine();
    }

    private void ShowMenu()
    {
        bool hasScores = _hof.HasAny();
        Console.WriteLine("1. " + (_settings.Language == "EN" ? "New game" : "Nowa gra"));
        if (hasScores)
            Console.WriteLine("2. " + (_settings.Language == "EN" ? "Hall of Fame" : "Hall of Fame"));
        Console.WriteLine((hasScores ? "3. " : "2. ") + (_settings.Language == "EN" ? "Settings" : "Ustawienia"));
        Console.WriteLine((hasScores ? "4. " : "3. ") + (_settings.Language == "EN" ? "Exit" : "Wyjście"));
        Console.Write(" > ");
    }

    private void Pause()
    {
        Console.WriteLine();
        Console.Write(_settings.Language == "EN" ? "Press Enter..." : "Naciśnij Enter...");
        Console.ReadLine();
    }
}
