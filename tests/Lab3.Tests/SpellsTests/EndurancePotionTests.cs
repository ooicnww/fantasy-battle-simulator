using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.GameBoard;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellsTests;

public class EndurancePotionTests
{
    [Fact]
    public void ShouldIncreaseHealthByFive()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("hero", "fighter", catalog);
        var potion = new EndurancePotion();

        int initialHealth = board.GetCreatures()["hero"].HealthRate;
        board.ApplySpell("hero", potion);
        int newHealth = board.GetCreatures()["hero"].HealthRate;

        Assert.Equal(initialHealth + 5, newHealth);
    }

    [Fact]
    public void ShouldNotChangeAttackRate()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("hero", "fighter", catalog);
        var potion = new EndurancePotion();

        int initialAttack = board.GetCreatures()["hero"].AttackRate;
        board.ApplySpell("hero", potion);
        int newAttack = board.GetCreatures()["hero"].AttackRate;

        Assert.Equal(initialAttack, newAttack);
    }

    [Fact]
    public void ShouldBePermanentEffect()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("hero", "fighter", catalog);
        var potion = new EndurancePotion();

        board.ApplySpell("hero", potion);
        int afterCast = board.GetCreatures()["hero"].HealthRate;

        board.GetCreatures()["hero"].GetDamage(3);
        Assert.True(afterCast - board.GetCreatures()["hero"].HealthRate == 3);
    }

    [Fact]
    public void ShouldAffectOnlyTargetCreature()
    {
        var catalog = new Catalog();
        catalog.AddItem("fighter", new EvilFighterFactory());

        var board = new Board();
        board.AddCreature("fighter1", "fighter", catalog);
        board.AddCreature("fighter2", "fighter", catalog);
        var potion = new EndurancePotion();

        board.ApplySpell("fighter1", potion);

        int fighter1Health = board.GetCreatures()["fighter1"].HealthRate;
        int fighter2Health = board.GetCreatures()["fighter2"].HealthRate;

        Assert.NotEqual(fighter1Health, fighter2Health);
    }
}
