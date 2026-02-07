using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTests;

public class ChestMimicTests
{
    [Fact]
    public void ShouldHaveCorrectInitialStats()
    {
        var catalog = new Catalog();
        catalog.AddItem("mimic", new ChestMimicFactory());

        ICreature mimic = catalog.CreateClone("mimic");

        Assert.Equal(1, mimic.AttackRate);
        Assert.Equal(1, mimic.HealthRate);
    }

    [Fact]
    public void Attack_ShouldCopyMaxStatsFromTarget()
    {
        var catalog = new Catalog();
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature mimic = catalog.CreateClone("mimic");
        ICreature fighter = catalog.CreateClone("fighter");

        mimic.AttackOther(fighter);

        Assert.Equal(1, mimic.AttackRate);
        Assert.Equal(6, mimic.HealthRate);
    }

    [Fact]
    public void Attack_StrongerEnemy_ShouldIncreaseAttackAndHealth()
    {
        var catalog = new Catalog();
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("analyst", new FightAnalystFactory());

        ICreature mimic = catalog.CreateClone("mimic");
        ICreature analyst = catalog.CreateClone("analyst");

        mimic.AttackOther(analyst);

        Assert.Equal(2, mimic.AttackRate);
        Assert.Equal(4, mimic.HealthRate);
    }

    [Fact]
    public void Attack_WeakerEnemy_ShouldKeepOwnStats()
    {
        var catalog = new Catalog();
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature mimic = catalog.CreateClone("mimic");
        mimic.ChangeRates(5, 10);
        ICreature fighter = catalog.CreateClone("fighter");

        mimic.AttackOther(fighter);

        Assert.Equal(6, mimic.AttackRate);
        Assert.Equal(11, mimic.HealthRate);
    }

    [Fact]
    public void Clone_ShouldBeIndependent()
    {
        var catalog = new Catalog();
        catalog.AddItem("mimic", new ChestMimicFactory());

        ICreature original = catalog.CreateClone("mimic");
        ICreature clone = original.Clone();

        Assert.NotSame(original, clone);
        Assert.Equal(1, clone.AttackRate);
        Assert.Equal(1, clone.HealthRate);
    }
}
