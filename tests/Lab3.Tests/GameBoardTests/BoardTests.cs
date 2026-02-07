using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.GameBoard;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using System.Collections.ObjectModel;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.GameBoardTests;

public class BoardTests
{
    [Fact]
    public void AddCreature_ShouldReturnSuccess_WhenValid()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();

        IResult result = board.AddCreature("A1", "analyst", catalog);

        Assert.IsType<SuccessResult>(result);
        Assert.True(board.GetCreatures().ContainsKey("A1"));
    }

    [Fact]
    public void AddCreature_ShouldReturnFail_WhenDuplicateName()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();

        board.AddCreature("A1", "analyst", catalog);
        IResult result = board.AddCreature("A1", "analyst", catalog);

        Assert.IsType<FailResult>(result);
    }

    [Fact]
    public void AddCreature_ShouldReturnFail_WhenMoreThanSeven()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();

        for (int i = 0; i < 7; i++)
            board.AddCreature($"A{i}", "analyst", catalog);

        IResult result = board.AddCreature("A8", "analyst", catalog);

        Assert.IsType<FailResult>(result);
    }

    [Fact]
    public void ApplySpell_ShouldReturnSuccess_WhenCreatureExists()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();
        board.AddCreature("A1", "analyst", catalog);

        var spell = new PowerPotion();
        IResult result = board.ApplySpell("A1", spell);

        Assert.IsType<SuccessResult>(result);
        Assert.True(board.GetCreature("A1").AttackRate > 2);
    }

    [Fact]
    public void ApplySpell_ShouldReturnFail_WhenCreatureNotExists()
    {
        var board = new Board();
        var spell = new PowerPotion();

        IResult result = board.ApplySpell("A1", spell);

        Assert.IsType<FailResult>(result);
    }

    [Fact]
    public void ApplyModify_ShouldReturnSuccess_WhenCreatureExists()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();
        board.AddCreature("A1", "analyst", catalog);

        var factory = new AttackMasterFactory();
        IResult result = board.ApplyModify("A1", factory);

        Assert.IsType<SuccessResult>(result);
    }

    [Fact]
    public void ApplyModify_ShouldReturnFail_WhenCreatureNotExists()
    {
        var board = new Board();
        var factory = new AttackMasterFactory();

        IResult result = board.ApplyModify("A1", factory);

        Assert.IsType<FailResult>(result);
    }

    [Fact]
    public void ReturnAttackers_ShouldReturnOnlyCreaturesWithPositiveAttackAndHealth()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();
        board.AddCreature("A1", "analyst", catalog);
        board.AddCreature("A2", "analyst", catalog);

        ICreature creature = board.GetCreature("A1");
        ICreature zeroHealth = creature.Clone();
        zeroHealth.GetDamage(zeroHealth.HealthRate);

        board.AddCreature("dead", zeroHealth);

        ReadOnlyCollection<ICreature> attackers = board.ReturnAttackers();

        Assert.DoesNotContain(zeroHealth, attackers);
    }

    [Fact]
    public void ReturnDefenders_ShouldReturnOnlyCreaturesWithPositiveHealth()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();
        board.AddCreature("A1", "analyst", catalog);
        board.AddCreature("A2", "analyst", catalog);

        ICreature dead = board.GetCreature("A1").Clone();
        dead.GetDamage(dead.HealthRate);

        board.AddCreature("dead", dead);

        ReadOnlyCollection<ICreature> defenders = board.ReturnDefenders();

        Assert.DoesNotContain(dead, defenders);
    }

    [Fact]
    public void CloneBoard_ShouldCreateIndependentCopy()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        var board = new Board();
        board.AddCreature("A1", "analyst", catalog);

        Board cloned = board.CloneBoard();
        ICreature original = board.GetCreature("A1");
        ICreature copy = cloned.GetCreature("A1");

        Assert.NotSame(original, copy);
        Assert.Equal(original.AttackRate, copy.AttackRate);
        Assert.Equal(original.HealthRate, copy.HealthRate);
    }
}
