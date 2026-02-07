using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;

public class AmuletMasterFactory : ICreatureFactory
{
    public ICreature CreateCreature()
    {
    ICreature creature = new AmuletMaster();

    creature = new MagicShieldFactory().ApplyModification(creature);
    creature = new AttackMasterFactory().ApplyModification(creature);

    return creature;
    }
}