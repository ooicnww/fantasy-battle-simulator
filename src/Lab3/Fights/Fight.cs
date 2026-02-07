using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.GameBoard;
using Itmo.ObjectOrientedProgramming.Lab3.GameOverTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Fights;

public class Fight
{
    public Board Player1 { get; } = new Board();

    public Board Player2 { get; } = new Board();

    public (ICreature Attacker, ICreature Defender) ChooseOpponentCreatures(Board attackerBoard, Board defenderBoard)
    {
        var attackers = attackerBoard.ReturnAttackers().ToList();
        var defenders = defenderBoard.ReturnDefenders().ToList();

        ICreature attacker = attackers.First();
        ICreature defender = defenders.First();

        return (attacker, defender);
    }

    public IGameOver Start()
    {
        Board clonedPlayer1 = Player1.CloneBoard();
        Board clonedPlayer2 = Player2.CloneBoard();

        var players = new List<Board> { clonedPlayer1,  clonedPlayer2 };
        int step = 0;

        while (true)
        {
            Board attackerBoard = players[step % 2];
            Board defenderBoard = players[(step + 1) % 2];

            bool attackerHasAttackers = attackerBoard.ReturnAttackers().Count != 0;
            bool defenderHasDefenders = defenderBoard.ReturnDefenders().Count != 0;

            if (attackerHasAttackers && !defenderHasDefenders)
            {
                return new WinResult("Player" + ((step % 2) + 1).ToString());
            }
            else if (!attackerHasAttackers && !defenderHasDefenders)
            {
                return new DrawResult();
            }
            else if (!attackerHasAttackers && defenderHasDefenders)
            {
                step++;
            }
            else
            {
                (ICreature Attacker, ICreature Defender) pair = ChooseOpponentCreatures(attackerBoard, defenderBoard);
                pair.Attacker.AttackOther(pair.Defender);
                step++;
            }
        }
    }
}
