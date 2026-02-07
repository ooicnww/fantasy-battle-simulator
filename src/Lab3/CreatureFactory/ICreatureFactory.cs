using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;

public interface ICreatureFactory
{
    ICreature CreateCreature();
}