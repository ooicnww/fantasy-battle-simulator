using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class BaseCreature : ICreature
{
    public int AttackRate { get; protected set; }

    public int HealthRate { get; protected set; }

    public virtual void AttackOther(ICreature other)
    {
        other.GetDamage(AttackRate);
    }

    public virtual IResult ChangeRates(int attack, int health)
    {
        if (AttackRate + attack >= 0 && HealthRate + health >= 0)
        {
            AttackRate += attack;
            HealthRate += health;
            return new SuccessResult();
        }

        return new FailResult();
    }

    public virtual void GetDamage(int damage)
    {
        HealthRate -= damage;
    }

    public abstract ICreature Clone();
}