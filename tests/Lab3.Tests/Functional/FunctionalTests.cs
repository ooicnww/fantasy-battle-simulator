using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Fights;
using Itmo.ObjectOrientedProgramming.Lab3.GameOverTypes;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.Functional;

public class FunctionalTests
{
    [Fact]
    public void Functional_Player1Win_1()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("fighter", new EvilFighterFactory());

        var fight = new Fight();
        fight.Player1.AddCreature("hero", "analyst", catalog);
        fight.Player2.AddCreature("villain", "fighter", catalog);

        IGameOver result = fight.Start();

        Assert.Contains("Player1", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Functional_Player1Win_2()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("evil fighter", new EvilFighterFactory());
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("undying horror", new UndyingHorrorFactory());
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        var fight = new Fight();

        fight.Player1.AddCreature("Analyst", "analyst", catalog);
        fight.Player1.AddCreature("Mimic", "mimic", catalog);
        fight.Player1.AddCreature("Horror", "undying horror", catalog);

        fight.Player2.AddCreature("Fighter", "evil fighter", catalog);
        fight.Player2.AddCreature("AmuletMaster", "amulet master", catalog);

        var powerPotion = new PowerPotion();
        var protectionAmulet = new ProtectionAmulet();

        fight.Player1.ApplySpell("Analyst", powerPotion);
        fight.Player2.ApplySpell("AmuletMaster", protectionAmulet);

        fight.Player1.ApplyModify("Horror", new AttackMasterFactory());
        fight.Player2.ApplyModify("Fighter", new MagicShieldFactory());

        IGameOver result = fight.Start();

        Assert.Contains("Player1", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]

    public void Functional_Player1Win_3()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("evil fighter", new EvilFighterFactory());
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("undying horror", new UndyingHorrorFactory());
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        var fight = new Fight();

        fight.Player1.AddCreature("Fighter1", "evil fighter", catalog);
        fight.Player1.AddCreature("Analyst", "analyst", catalog);
        fight.Player1.AddCreature("Mimic", "mimic", catalog);
        fight.Player1.AddCreature("Horror", "undying horror", catalog);
        fight.Player1.AddCreature("Fighter2", "evil fighter", catalog);
        fight.Player1.AddCreature("AmuletMaster", "amulet master", catalog);

        fight.Player2.AddCreature("AmuletMaster", "amulet master", catalog);
        fight.Player2.AddCreature("Horror", "undying horror", catalog);
        fight.Player2.AddCreature("Analyst", "analyst", catalog);
        fight.Player2.AddCreature("Fighter", "evil fighter", catalog);
        fight.Player2.AddCreature("Mimic", "mimic", catalog);

        fight.Player1.ApplySpell("Analyst", new ProtectionAmulet());
        fight.Player1.ApplySpell("AmuletMaster", new EndurancePotion());
        fight.Player1.ApplySpell("Fighter1", new PowerPotion());

        fight.Player1.ApplySpell("AmuletMaster", new ProtectionAmulet());
        fight.Player1.ApplySpell("Horror", new MagicMirror());
        fight.Player1.ApplySpell("Mimic", new ProtectionAmulet());

        fight.Player1.ApplyModify("Fighter1", new AttackMasterFactory());
        fight.Player1.ApplyModify("Fighter2", new MagicShieldFactory());
        fight.Player1.ApplyModify("Horror", new AttackMasterFactory());

        fight.Player2.ApplyModify("Mimic", new AttackMasterFactory());
        fight.Player2.ApplyModify("AmuletMaster", new MagicShieldFactory());
        fight.Player2.ApplyModify("Fighter", new MagicShieldFactory());

        IGameOver result = fight.Start();
        Assert.Contains("Player1", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Functional_Player2Win_1()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("evil fighter", new EvilFighterFactory());
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("undying horror", new UndyingHorrorFactory());
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        var fight = new Fight();

        fight.Player1.AddCreature("Analyst", "analyst", catalog);
        fight.Player1.AddCreature("Mimic", "mimic", catalog);
        fight.Player1.AddCreature("Fighter", "evil fighter", catalog);
        fight.Player1.AddCreature("Horror", "undying horror", catalog);
        fight.Player1.AddCreature("AmuletMaster", "amulet master", catalog);

        fight.Player2.AddCreature("Analyst2", "analyst", catalog);
        fight.Player2.AddCreature("Fighter2", "evil fighter", catalog);
        fight.Player2.AddCreature("Horror2", "undying horror", catalog);
        fight.Player2.AddCreature("AmuletMaster2", "amulet master", catalog);
        fight.Player2.AddCreature("Mimic2", "mimic", catalog);

        fight.Player1.ApplySpell("Analyst", new PowerPotion());
        fight.Player1.ApplySpell("Horror", new PowerPotion());

        fight.Player2.ApplySpell("Fighter2", new EndurancePotion());
        fight.Player2.ApplySpell("Horror2", new ProtectionAmulet());
        fight.Player2.ApplySpell("AmuletMaster2", new EndurancePotion());
        fight.Player2.ApplyModify("Fighter2", new MagicShieldFactory());
        fight.Player2.ApplyModify("AmuletMaster2", new AttackMasterFactory());

        IGameOver result = fight.Start();
        Assert.Contains("Player2", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Functional_Player1Win_4()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("evil fighter", new EvilFighterFactory());
        catalog.AddItem("mimic", new ChestMimicFactory());
        catalog.AddItem("undying horror", new UndyingHorrorFactory());
        catalog.AddItem("amulet master", new AmuletMasterFactory());

        var fight = new Fight();

        fight.Player1.AddCreature("Analyst", "analyst", catalog);
        fight.Player1.AddCreature("Fighter", "evil fighter", catalog);
        fight.Player1.AddCreature("Horror", "undying horror", catalog);

        fight.Player2.AddCreature("Analyst2", "analyst", catalog);
        fight.Player2.AddCreature("Fighter2", "evil fighter", catalog);
        fight.Player2.AddCreature("Horror2", "undying horror", catalog);

        fight.Player1.ApplySpell("Analyst", new PowerPotion());
        fight.Player1.ApplySpell("Horror", new EndurancePotion());

        fight.Player2.ApplySpell("Analyst2", new PowerPotion());
        fight.Player2.ApplySpell("Horror2", new EndurancePotion());

        fight.Player1.ApplyModify("Fighter", new AttackMasterFactory());
        fight.Player2.ApplyModify("Fighter2", new AttackMasterFactory());

        IGameOver result = fight.Start();

        Assert.Contains("Player1", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Functional_Player1Win_5()
    {
        var catalog = new Catalog();
        catalog.AddItem("analyst", new FightAnalystFactory());
        catalog.AddItem("evil fighter", new EvilFighterFactory());
        catalog.AddItem("undying horror", new UndyingHorrorFactory());

        var fight = new Fight();

        fight.Player1.AddCreature("Analyst", "analyst", catalog);
        fight.Player1.AddCreature("Horror", "undying horror", catalog);

        fight.Player2.AddCreature("Fighter", "evil fighter", catalog);
        fight.Player2.AddCreature("Horror2", "undying horror", catalog);

        fight.Player1.ApplySpell("Analyst", new MagicMirror());
        fight.Player1.ApplySpell("Horror", new PowerPotion());

        fight.Player2.ApplySpell("Fighter", new MagicMirror());
        fight.Player2.ApplySpell("Horror2", new PowerPotion());

        IGameOver result = fight.Start();

        Assert.Contains("Player1", result.Description, StringComparison.OrdinalIgnoreCase);
    }
}