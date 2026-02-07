using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerPotion : ISpell
{
    public ICreature ApplyTo(ICreature target)
    {
        target.ChangeRates(5, 0);
        return target;
    }
}