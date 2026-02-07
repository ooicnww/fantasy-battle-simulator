namespace Itmo.ObjectOrientedProgramming.Lab3.GameOverTypes;

public class WinResult : IGameOver
{
    public string Description { get;  }

    public WinResult(string winnerName)
    {
        Description = winnerName;
    }
}