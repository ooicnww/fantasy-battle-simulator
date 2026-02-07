namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class EvilFighter : BaseCreature
{
    public EvilFighter()
    {
        AttackRate = 1;
        HealthRate = 6;
    }

    public override ICreature Clone()
    {
        return new EvilFighter()
        {
            AttackRate = AttackRate,
            HealthRate = HealthRate,
        };
    }

    public override void GetDamage(int damage)
    {
        if (damage < HealthRate)
        {
            AttackRate *= 2;
        }

        base.GetDamage(damage);
    }
}
