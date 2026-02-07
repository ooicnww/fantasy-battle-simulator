using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;

public interface IModifierFactory
{
    ICreature ApplyModification(ICreature creature);
}
