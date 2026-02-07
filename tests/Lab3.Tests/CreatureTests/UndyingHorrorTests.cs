using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTests;

public class UndyingHorrorTests
{
    [Fact]
    public void ShouldHaveCorrectInitialStats()
    {
        var horror = new UndyingHorror();
        Assert.Equal(4, horror.AttackRate);
        Assert.Equal(4, horror.HealthRate);
    }

    [Fact]
    public void ShouldSurviveOnceAfterFatalDamage()
    {
        var horror = new UndyingHorror();
        horror.GetDamage(10);
        Assert.Equal(1, horror.HealthRate);
    }

    [Fact]
    public void ShouldDieAfterSecondFatalDamage()
    {
        var horror = new UndyingHorror();
        horror.GetDamage(10);
        horror.GetDamage(5);
        Assert.True(horror.HealthRate <= 0);
    }

    [Fact]
    public void ShouldKeepAttackRateAfterResurrection()
    {
        var horror = new UndyingHorror();
        int initialAttack = horror.AttackRate;
        horror.GetDamage(10);
        Assert.Equal(initialAttack, horror.AttackRate);
    }

    [Fact]
    public void AttackOther_ShouldDealCorrectDamage()
    {
        var horror = new UndyingHorror();
        var target = new EvilFighter();
        int initialHealth = target.HealthRate;
        horror.AttackOther(target);
        Assert.Equal(initialHealth - horror.AttackRate, target.HealthRate);
    }

    [Fact]
    public void Clone_ShouldBeIndependent()
    {
        var catalog = new Catalog();
        catalog.AddItem("horror", new UndyingHorrorFactory());

        ICreature clone1 = catalog.CreateClone("horror");
        ICreature clone2 = catalog.CreateClone("horror");

        clone1.GetDamage(5);
        Assert.NotEqual(clone1.HealthRate, clone2.HealthRate);
    }
}
