using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;

public class ChestMimicFactory : ICreatureFactory
{
    public ICreature CreateCreature()
    {
        return new ChestMimic();
    }
}