namespace GuessNumber2;

public class PlusMode : GameMode
{
    public override HallOfFameEntry? Play(string difficulty, bool betMode, string language)
    {
        int max = difficulty switch { "E" => 50, "M" => 100, _ => 250 };
        int secret = _random.Next(1, max + 1);
        int changeAfter = _random.Next(6, 9);
        int attempts = 0;
        var start = DateTime.Now;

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
                PrintMessage(language, guess < secret);
            }

            if (attempts == changeAfter)
            {
                secret = _random.Next(1, max + 1);
                changeAfter += _random.Next(6, 9);
                Console.WriteLine(language == "EN"
                    ? "The hidden number changed!"
                    : "Ukryta liczba została przelosowana!");
            }
        }
    }
}
