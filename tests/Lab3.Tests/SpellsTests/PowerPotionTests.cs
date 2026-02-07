using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class PowerPotionTests
{
    [Fact]
    public void ApplyTo_ShouldIncreaseAttackByFive()
    {
        var creature = new FightAnalyst();
        int initialAttack = creature.AttackRate;
        var potion = new PowerPotion();
        potion.ApplyTo(creature);
        Assert.Equal(initialAttack + 5, creature.AttackRate);
    }

    [Fact]
    public void ApplyTo_ShouldNotChangeHealth()
    {
        var creature = new FightAnalyst();
        int initialHealth = creature.HealthRate;
        var potion = new PowerPotion();
        potion.ApplyTo(creature);
        Assert.Equal(initialHealth, creature.HealthRate);
    }

    [Fact]
    public void MultipleApplications_ShouldStackAttackBonus()
    {
        var creature = new FightAnalyst();
        var potion = new PowerPotion();
        potion.ApplyTo(creature);
        potion.ApplyTo(creature);
        Assert.Equal(12, creature.AttackRate);
    }

    [Fact]
    public void ApplyTo_ShouldReturnSameInstance()
    {
        ICreature creature = new FightAnalyst();
        var potion = new PowerPotion();
        ICreature result = potion.ApplyTo(creature);
        Assert.Same(creature, result);
    }
}
