using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class ProtectionAmulet : ISpell
{
    public ICreature ApplyTo(ICreature target)
    {
        return new MagicShieldFactory().ApplyModification(target);
    }
}