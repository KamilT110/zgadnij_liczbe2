namespace GuessNumber2;

public class Game
{
    private readonly Random _random = new();

    public HallOfFameEntry? Play(string difficulty, bool plusMode, bool betMode, string language)
    {
        int max = difficulty switch
        {
            "E" => 50,
            "M" => 100,
            _ => 250
        };

        int secret = _random.Next(1, max + 1);
        int changeAfter = plusMode ? _random.Next(6, 9) : -1;
        int attempts = 0;
        int limit = int.MaxValue;

        var start = DateTime.Now;

        if (betMode)
        {
            Console.Write(language == "EN"
                ? "Enter maximum attempts: "
                : "Podaj maksymalną liczbę prób: ");
            while (!int.TryParse(Console.ReadLine(), out limit) || limit < 1)
            {
                Console.Write(language == "EN"
                    ? "Wrong value, try again: "
                    : "Zła wartość, spróbuj ponownie: ");
            }
        }

        while (true)
        {
            attempts++;
            Console.Write((language == "EN" ? "Attempt" : "Próba") + $" {attempts}: ");

            if (!int.TryParse(Console.ReadLine(), out int guess))
            {
                Console.WriteLine(language == "EN"
                    ? "Error: you entered text instead of a number."
                    : "Błąd: wpisano literę lub tekst zamiast liczby.");
                continue;
            }
            else if (guess == secret)
            {
                var seconds = Math.Max(1, (int)(DateTime.Now - start).TotalSeconds);
                Console.WriteLine(language == "EN" ? "You won!" : "Wygrałeś!");
                Console.Write(language == "EN" ? "Enter your name: " : "Podaj swoje imię: ");
                var name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name)) name = language == "EN" ? "Player" : "Gracz";
                return new HallOfFameEntry
                {
                    Name = name.Trim(),
                    Difficulty = difficulty,
                    Attempts = attempts,
                    Seconds = seconds
                };
            }
            else
            {
                PrintMessage(language, guess < secret, false);
            }

            if (plusMode && attempts == changeAfter)
            {
                secret = _random.Next(1, max + 1);
                changeAfter += _random.Next(6, 9);
                Console.WriteLine(language == "EN"
                    ? "The hidden number changed!"
                    : "Ukryta liczba została przelosowana!");
            }

            if (attempts >= limit)
            {
                var seconds = Math.Max(1, (int)(DateTime.Now - start).TotalSeconds);
                Console.WriteLine(language == "EN"
                    ? $"No more attempts. The number was {secret}."
                    : $"Koniec prób. Liczba to była {secret}.");
                Console.WriteLine(language == "EN"
                    ? $"Game time: {seconds} seconds"
                    : $"Czas gry: {seconds} sekund");
                return null;
            }
        }
    }

    private void PrintMessage(string language, bool tooLow, bool invalid)
    {
        string[] lowPl =
        {
            "Za mała liczba.",
            "Pudło, za nisko.",
            "To za mało.",
            "Spróbuj większą liczbę.",
            "Nie, jest wyżej."
        };

        string[] highPl =
        {
            "Za duża liczba.",
            "Pudło, za wysoko.",
            "To za dużo.",
            "Spróbuj mniejszą liczbę.",
            "Nie, jest niżej."
        };

        string[] lowEn =
        {
            "Too low.",
            "Lower number.",
            "Go higher.",
            "Try a bigger number.",
            "No, it's above."
        };

        string[] highEn =
        {
            "Too high.",
            "Go lower.",
            "Try a smaller number.",
            "No, it's below.",
            "Not that high."
        };

        var list = language == "EN"
            ? (tooLow ? lowEn : highEn)
            : (tooLow ? lowPl : highPl);

        Console.WriteLine(list[Random.Shared.Next(list.Length)]);
        if (invalid)
        {
            Console.WriteLine(language == "EN" ? "Wrong input counts as a try." : "Błędne wpisanie liczy się jako próba.");
        }
    }
}
