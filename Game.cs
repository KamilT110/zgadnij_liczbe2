namespace GuessNumber2;

public class Game
{
    public HallOfFameEntry? Play(string difficulty, bool plusMode, bool betMode, string language)
    {
        GameMode mode = plusMode ? new PlusMode() : new StandardMode();
        return mode.Play(difficulty, betMode, language);
    }
}
