using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    int AttackRate { get; }

    int HealthRate { get; }

    void AttackOther(ICreature other);

    void GetDamage(int damage);

    IResult ChangeRates(int attack, int health);

    ICreature Clone();
}