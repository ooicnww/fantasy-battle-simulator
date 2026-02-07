using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModifiersTests;

public class MagicShieldFactoryTests
{
    [Fact]
    public void ShouldApplyShieldSuccessfully()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        ICreature fighter = catalog.CreateClone("fighter");

        var factory = new MagicShieldFactory();
        ICreature modified = factory.ApplyModification(fighter);

        Assert.NotNull(modified);
    }

    [Fact]
    public void FirstHit_ShouldNotDealDamage()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        catalog.AddItem("analyst", new FightAnalystFactory());

        ICreature shielded = catalog.CreateClone("fighter");
        var factory = new MagicShieldFactory();
        ICreature modified = factory.ApplyModification(shielded);

        ICreature attacker = catalog.CreateClone("analyst");
        int initialHealth = modified.HealthRate;

        attacker.AttackOther(modified);

        Assert.Equal(initialHealth, modified.HealthRate);
    }

    [Fact]
    public void SecondHit_ShouldDealDamage()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        catalog.AddItem("analyst", new FightAnalystFactory());

        ICreature shielded = catalog.CreateClone("fighter");
        var factory = new MagicShieldFactory();
        ICreature modified = factory.ApplyModification(shielded);

        ICreature attacker = catalog.CreateClone("analyst");
        attacker.AttackOther(modified);
        attacker.AttackOther(modified);

        Assert.True(modified.HealthRate < 6);
    }

    [Fact]
    public void Clone_ShouldBeIndependent()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature clone1 = catalog.CreateClone("fighter");
        ICreature clone2 = catalog.CreateClone("fighter");

        var factory = new MagicShieldFactory();
        ICreature modified1 = factory.ApplyModification(clone1);

        clone1.GetDamage(3);
        Assert.NotEqual(clone1.HealthRate, clone2.HealthRate);
    }
}
