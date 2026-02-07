using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class AttackMastery : ModifierDecorator
{
    public AttackMastery(ICreature inner)
    : base(inner) { }

    public override void AttackOther(ICreature other)
    {
        base.AttackOther(other);
        if (AttackRate > 0)
        {
            base.AttackOther(other);
        }
    }

    public override ICreature Clone()
    {
        return new AttackMastery(Inner.Clone());
    }
}