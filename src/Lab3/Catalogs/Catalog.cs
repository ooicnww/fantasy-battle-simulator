using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalogs;

public class Catalog
{
    public Dictionary<string, ICreature> Items { get; } = new();

    public void AddItem(string name, ICreatureFactory factory)
    {
        Items[name] = factory.CreateCreature();
    }

    public ICreature CreateClone(string name)
    {
        return Items[name].Clone();
    }
}