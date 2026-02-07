using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CatalogTest;

public class CatalogTests
{
    [Fact]
    public void AddItem_ShouldStoreFactory()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        ICreature creature = catalog.CreateClone("analyst");
        Assert.NotNull(creature);
        Assert.IsType<FightAnalyst>(creature);
    }

    [Fact]
    public void AddItem_WithSameKey_ShouldReplaceFactory()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        ICreature first = catalog.CreateClone("fighter");
        catalog.AddItem("fighter", new FightAnalystFactory());
        ICreature second = catalog.CreateClone("fighter");
        Assert.IsType<FightAnalyst>(second);
        Assert.NotEqual(first.GetType(), second.GetType());
    }

    [Fact]
    public void CreateClone_ShouldReturnIndependentCopies()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        ICreature first = catalog.CreateClone("fighter");
        ICreature second = catalog.CreateClone("fighter");
        Assert.NotSame(first, second);
    }

    [Fact]
    public void CreateClone_ShouldThrowIfNameNotFound()
    {
        var catalog = new Catalog();
        Assert.Throws<KeyNotFoundException>(() => catalog.CreateClone("unknown"));
    }
}
