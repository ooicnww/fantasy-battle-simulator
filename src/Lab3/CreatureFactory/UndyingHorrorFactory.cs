using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;

public class UndyingHorrorFactory : ICreatureFactory
{
    public ICreature CreateCreature()
    {
        return new UndyingHorror();
    }
}