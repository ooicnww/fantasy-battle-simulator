using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTests;

public class EvilFighterTests
{
    [Fact]
    public void ShouldHaveCorrectInitialStats()
    {
        var fighter = new EvilFighter();
        Assert.Equal(1, fighter.AttackRate);
        Assert.Equal(6, fighter.HealthRate);
    }

    [Fact]
    public void GetDamage_ShouldReduceHealth()
    {
        var fighter = new EvilFighter();
        fighter.GetDamage(2);
        Assert.Equal(4, fighter.HealthRate);
    }

    [Fact]
    public void GetDamage_ShouldDoubleAttackOnNonLethalDamage()
    {
        var fighter = new EvilFighter();
        fighter.GetDamage(2);
        Assert.Equal(2, fighter.AttackRate);
    }

    [Fact]
    public void GetDamage_ShouldNotDoubleAttack_WhenDamageIsLethal()
    {
        var fighter = new EvilFighter();
        fighter.GetDamage(6);
        Assert.Equal(1, fighter.AttackRate);
    }

    [Fact]
    public void AttackOther_ShouldDealCorrectDamage()
    {
        var fighter = new EvilFighter();
        var target = new FightAnalyst();
        int initialHealth = target.HealthRate;
        fighter.AttackOther(target);
        Assert.Equal(initialHealth - fighter.AttackRate, target.HealthRate);
    }

    [Fact]
    public void Clone_ShouldBeIndependent()
    {
        var catalog = new Catalogs.Catalog();
        catalog.AddItem("fighter", new CreatureFactory.EvilFighterFactory());

        ICreature clone1 = catalog.CreateClone("fighter");
        ICreature clone2 = catalog.CreateClone("fighter");

        clone1.GetDamage(3);
        Assert.NotEqual(clone1.HealthRate, clone2.HealthRate);
    }

    [Fact]
    public void Attack_ShouldNotChangeOwnAttackRate()
    {
        var fighter = new EvilFighter();
        var target = new FightAnalyst();
        int initialAttack = fighter.AttackRate;
        fighter.AttackOther(target);
        Assert.Equal(initialAttack, fighter.AttackRate);
    }
}
