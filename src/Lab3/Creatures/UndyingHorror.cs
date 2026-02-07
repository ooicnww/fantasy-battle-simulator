namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class UndyingHorror : BaseCreature
{
    private bool _wasDied;

    public UndyingHorror()
    {
        AttackRate = 4;
        HealthRate = 4;
    }

    public override ICreature Clone()
    {
        return new UndyingHorror()
        {
            AttackRate = AttackRate,
            HealthRate = HealthRate,
            _wasDied = _wasDied,
        };
    }

    public override void GetDamage(int damage)
    {
        if (!_wasDied && damage >= HealthRate)
        {
            _wasDied = true;
            HealthRate = 1;
        }
        else
        {
            base.GetDamage(damage);
        }
    }
}
