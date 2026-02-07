using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class ProtectionAmuletTests
{
    [Fact]
    public void ApplyTo_ShouldGrantMagicShield()
    {
        ICreature creature = new FightAnalyst();
        var amulet = new ProtectionAmulet();
        ICreature protectedCreature = amulet.ApplyTo(creature);
        var attacker = new EvilFighter();
        int initialHealth = protectedCreature.HealthRate;
        attacker.AttackOther(protectedCreature);
        Assert.Equal(initialHealth, protectedCreature.HealthRate);
    }

    [Fact]
    public void Shield_ShouldWorkOnlyOnce()
    {
        ICreature creature = new FightAnalyst();
        var amulet = new ProtectionAmulet();
        ICreature protectedCreature = amulet.ApplyTo(creature);
        var attacker = new EvilFighter();
        attacker.AttackOther(protectedCreature);
        attacker.AttackOther(protectedCreature);
        Assert.True(protectedCreature.HealthRate < 4);
    }

    [Fact]
    public void ApplyTo_ShouldReturnWrappedCreature()
    {
        ICreature creature = new EvilFighter();
        var amulet = new ProtectionAmulet();
        ICreature result = amulet.ApplyTo(creature);
        Assert.NotSame(creature, result);
    }
}
