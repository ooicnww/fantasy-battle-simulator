using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public ICreature ApplyTo(ICreature target)
    {
        int oldAttack = target.AttackRate;
        int oldHealth = target.HealthRate;
        target.ChangeRates(oldHealth - oldAttack, oldAttack - oldHealth);

        return target;
    }
}
