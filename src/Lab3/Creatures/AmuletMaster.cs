namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class AmuletMaster : BaseCreature
{
    public AmuletMaster()
    {
        AttackRate = 5;
        HealthRate = 2;
    }

    public override ICreature Clone()
    {
        return new AmuletMaster()
        {
            AttackRate = AttackRate,
            HealthRate = HealthRate,
        };
    }
}
