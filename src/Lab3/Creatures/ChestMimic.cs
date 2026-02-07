namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class ChestMimic : BaseCreature
{
    public ChestMimic()
    {
        AttackRate = 1;
        HealthRate = 1;
    }

    public override ICreature Clone()
    {
        return new ChestMimic
        {
            AttackRate = AttackRate,
            HealthRate = HealthRate,
        };
    }

    public override void AttackOther(ICreature other)
    {
        AttackRate = Math.Max(other.AttackRate, AttackRate);
        HealthRate = Math.Max(other.HealthRate, HealthRate);
        base.AttackOther(other);
    }
}
