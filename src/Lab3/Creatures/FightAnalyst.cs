namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class FightAnalyst : BaseCreature
{
    public FightAnalyst()
    {
        AttackRate = 2;
        HealthRate = 4;
    }

    public override ICreature Clone()
    {
        return new FightAnalyst
        {
            AttackRate = AttackRate,
            HealthRate = HealthRate,
        };
    }

    public override void AttackOther(ICreature other)
    {
        AttackRate += 2;
        base.AttackOther(other);
    }
}
