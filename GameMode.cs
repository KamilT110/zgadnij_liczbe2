namespace GuessNumber2;

public abstract class GameMode
{
    protected readonly Random _random = new();

    public abstract HallOfFameEntry? Play(string difficulty, bool betMode, string language);

    protected void PrintMessage(string language, bool tooLow)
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
    }
}
