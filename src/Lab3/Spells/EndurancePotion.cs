using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class EndurancePotion : ISpell
{
    public ICreature ApplyTo(ICreature target)
    {
        target.ChangeRates(0, 5);
        return target;
    }
}