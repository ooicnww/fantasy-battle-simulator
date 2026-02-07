using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTests;

public class AmuletMasterTests
{
    [Fact]
    public void ShouldHaveCorrectInitialStats()
    {
        var catalog = new Catalog();
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        ICreature creature = catalog.CreateClone("amulet master");

        Assert.Equal(5, creature.AttackRate);
        Assert.Equal(2, creature.HealthRate);
    }

    [Fact]
    public void FirstAttack_ShouldBeBlockedByShield()
    {
        var catalog = new Catalog();
        catalog.AddItem("amulet master", new AmuletMasterFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature amuletMaster = catalog.CreateClone("amulet master");
        ICreature attacker = catalog.CreateClone("fighter");

        int initialHealth = amuletMaster.HealthRate;
        attacker.AttackOther(amuletMaster);

        Assert.Equal(initialHealth, amuletMaster.HealthRate);
    }

    [Fact]
    public void SecondAttack_ShouldDealDamage()
    {
        var catalog = new Catalog();
        catalog.AddItem("amulet master", new AmuletMasterFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        ICreature amuletMaster = catalog.CreateClone("amulet master");
        ICreature attacker = catalog.CreateClone("fighter");

        attacker.AttackOther(amuletMaster);
        int afterFirstHit = amuletMaster.HealthRate;

        attacker.AttackOther(amuletMaster);

        Assert.True(amuletMaster.HealthRate < afterFirstHit);
    }

    [Fact]
    public void Clone_ShouldBeIndependent()
    {
        var catalog = new Catalog();
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        ICreature original = catalog.CreateClone("amulet master");
        ICreature clone = original.Clone();

        Assert.NotSame(original, clone);
        Assert.Equal(5, clone.AttackRate);
    }
}
