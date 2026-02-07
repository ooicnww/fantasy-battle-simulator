using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTests;

public class FightAnalystTests
{
    [Fact]
    public void Attack_ShouldIncreaseAttackByTwo_BeforeAttack()
    {
        var analyst = new FightAnalyst();
        var target = new EvilFighter();
        int initialAttack = analyst.AttackRate;
        analyst.AttackOther(target);
        Assert.Equal(initialAttack + 2, analyst.AttackRate);
    }

    [Fact]
    public void Attack_ShouldDealDamageToTarget()
    {
        var analyst = new FightAnalyst();
        var target = new EvilFighter();
        int initialHealth = target.HealthRate;
        analyst.AttackOther(target);
        Assert.True(target.HealthRate < initialHealth);
    }

    [Fact]
    public void Clone_ShouldReturnIndependentCopy()
    {
        var original = new FightAnalyst();
        var clone = (FightAnalyst)original.Clone();
        clone.ChangeRates(3, 0);
        Assert.NotSame(original, clone);
        Assert.NotEqual(original.AttackRate, clone.AttackRate);
        Assert.Equal(2, original.AttackRate);
    }

    [Fact]
    public void MultipleAttacks_ShouldStackAttackBuff()
    {
        var analyst = new FightAnalyst();
        var target = new EvilFighter();
        analyst.AttackOther(target);
        analyst.AttackOther(target);
        Assert.Equal(6, analyst.AttackRate);
    }

    [Fact]
    public void Attack_ShouldAffectTargetAttackRate_WhenTargetIsEvilFighter()
    {
        var analyst = new FightAnalyst();
        var target = new EvilFighter();

        int initialTargetAttack = target.AttackRate;
        analyst.AttackOther(target);

        Assert.Equal(initialTargetAttack * 2, target.AttackRate);
    }
}
