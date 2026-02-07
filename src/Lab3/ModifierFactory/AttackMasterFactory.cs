using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;

public class AttackMasterFactory : IModifierFactory
{
    public ICreature ApplyModification(ICreature creature)
    {
        return new AttackMastery(creature);
    }
}
