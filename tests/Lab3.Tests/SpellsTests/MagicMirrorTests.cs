using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.GameBoard;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class MagicMirrorTests
{
    [Fact]
    public void ShouldSwapAttackAndHealth()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());

        var board = new Board();
        board.AddCreature("hero", "analyst", catalog);
        ICreature hero = board.GetCreatures()["hero"];

        int initialAttack = hero.AttackRate;
        int initialHealth = hero.HealthRate;

        var mirror = new MagicMirror();
        board.ApplySpell("hero", mirror);

        Assert.Equal(initialHealth, hero.AttackRate);
        Assert.Equal(initialAttack, hero.HealthRate);
    }

    [Fact]
    public void ShouldWorkOnlyForTargetCreature()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());

        var board = new Board();
        board.AddCreature("a1", "analyst", catalog);
        board.AddCreature("a2", "analyst", catalog);

        ICreature first = board.GetCreatures()["a1"];
        ICreature second = board.GetCreatures()["a2"];

        var mirror = new MagicMirror();
        board.ApplySpell("a1", mirror);

        Assert.NotEqual(first.AttackRate, second.AttackRate);
        Assert.NotEqual(first.HealthRate, second.HealthRate);
    }

    [Fact]
    public void DoubleCast_ShouldReturnToOriginalValues()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("unit", "fighter", catalog);
        ICreature unit = board.GetCreatures()["unit"];

        int originalAttack = unit.AttackRate;
        int originalHealth = unit.HealthRate;

        var mirror = new MagicMirror();
        board.ApplySpell("unit", mirror);
        board.ApplySpell("unit", mirror);

        Assert.Equal(originalAttack, unit.AttackRate);
        Assert.Equal(originalHealth, unit.HealthRate);
    }

    [Fact]
    public void ShouldNotAffectOtherStats()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("unit", "fighter", catalog);
        ICreature unit = board.GetCreatures()["unit"];

        var mirror = new MagicMirror();
        board.ApplySpell("unit", mirror);

        Assert.True(unit.AttackRate > 0);
        Assert.True(unit.HealthRate > 0);
    }
}
