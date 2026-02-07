using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public abstract class ModifierDecorator : ICreature
{
    protected ICreature Inner { get; }

    protected ModifierDecorator(ICreature inner)
    {
        Inner = inner;
    }

    public virtual int AttackRate => Inner.AttackRate;

    public virtual int HealthRate => Inner.HealthRate;

    public virtual void AttackOther(ICreature other)
    {
        Inner.AttackOther(other);
    }

    public virtual void GetDamage(int damage)
    {
        Inner.GetDamage(damage);
    }

    public virtual IResult ChangeRates(int attack, int health)
    {
        return Inner.ChangeRates(attack, health);
    }

    public abstract ICreature Clone();
}