using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModifiersTests;

public class AttackMasterFactoryTests
{
    [Fact]
    public void ShouldApplyModifierSuccessfully()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        ICreature fighter = catalog.CreateClone("fighter");

        var factory = new AttackMasterFactory();
        ICreature modified = factory.ApplyModification(fighter);

        Assert.NotNull(modified);
    }

    [Fact]
    public void ShouldAttackTwice_WhenStillAliveAfterFirstAttack()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());
        catalog.AddItem("analyst", new FightAnalystFactory());

        ICreature fighter = catalog.CreateClone("fighter");
        ICreature target = catalog.CreateClone("analyst");

        var factory = new AttackMasterFactory();
        ICreature modified = factory.ApplyModification(fighter);

        int initialHealth = target.HealthRate;
        modified.AttackOther(target);

        Assert.True(target.HealthRate <= initialHealth - (fighter.AttackRate * 2));
    }

    [Fact]
    public void ShouldAttackOnce_WhenDiesAfterFirstAttack()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature weakAttacker = catalog.CreateClone("analyst");
        ICreature strongTarget = catalog.CreateClone("fighter");

        var factory = new AttackMasterFactory();
        ICreature modified = factory.ApplyModification(weakAttacker);

        int initialHealth = strongTarget.HealthRate;
        modified.AttackOther(strongTarget);

        Assert.True(strongTarget.HealthRate >= initialHealth - (weakAttacker.AttackRate * 2));
    }

    [Fact]
    public void CloneWithModifier_ShouldBeIndependent()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature fighter1 = catalog.CreateClone("fighter");
        ICreature fighter2 = catalog.CreateClone("fighter");

        var factory = new AttackMasterFactory();
        ICreature modified1 = factory.ApplyModification(fighter1);

        fighter1.GetDamage(3);
        Assert.NotEqual(fighter1.HealthRate, fighter2.HealthRate);
    }
}
