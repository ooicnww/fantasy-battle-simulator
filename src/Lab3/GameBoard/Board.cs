using Itmo.ObjectOrientedProgramming.Lab3.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab3.GameBoard;

public class Board
{
    private readonly Dictionary<string, ICreature> _creaturesOnBoard = new();

    public IReadOnlyDictionary<string, ICreature> GetCreatures()
    {
        return _creaturesOnBoard;
    }

    public IResult AddCreature(string uniqueName, string name, Catalog catalog)
    {
        if (_creaturesOnBoard.Count >= 7 || _creaturesOnBoard.ContainsKey(uniqueName))
        {
            return new FailResult();
        }

        ICreature creature = catalog.CreateClone(name);
        _creaturesOnBoard[uniqueName] = creature;
        return new SuccessResult();
    }

    public IResult AddCreature(string uniqueName, ICreature creature)
    {
        if (_creaturesOnBoard.Count >= 7 || _creaturesOnBoard.ContainsKey(uniqueName))
        {
            return new FailResult();
        }

        _creaturesOnBoard[uniqueName] = creature;
        return new SuccessResult();
    }

    public IResult ApplySpell(string uniqueName, ISpell spell)
    {
        if (!_creaturesOnBoard.ContainsKey(uniqueName))
        {
            return new FailResult();
        }

        ICreature updatedCreature = spell.ApplyTo(_creaturesOnBoard[uniqueName]);
        _creaturesOnBoard[uniqueName] = updatedCreature;
        return new SuccessResult();
    }

    public ICreature GetCreature(string uniqueName)
    {
        return _creaturesOnBoard[uniqueName];
    }

    public ReadOnlyCollection<ICreature> ReturnAttackers()
    {
        var result = new List<ICreature>();

        foreach (ICreature creature in _creaturesOnBoard.Values)
        {
            if (creature.AttackRate > 0 && creature.HealthRate > 0)
            {
                result.Add(creature);
            }
        }

        return new ReadOnlyCollection<ICreature>(result);
    }

    public ReadOnlyCollection<ICreature> ReturnDefenders()
    {
        var result = new List<ICreature>();

        foreach (ICreature creature in _creaturesOnBoard.Values)
        {
            if (creature.HealthRate > 0)
            {
                result.Add(creature);
            }
        }

        return new ReadOnlyCollection<ICreature>(result);
    }

    public IResult ApplyModify(string uniqueName, IModifierFactory factory)
    {
        if (!_creaturesOnBoard.ContainsKey(uniqueName))
        {
            return new FailResult();
        }

        ICreature creature = _creaturesOnBoard[uniqueName];
        _creaturesOnBoard[uniqueName] = factory.ApplyModification(creature);
        return new SuccessResult();
    }

    public Board CloneBoard()
    {
        Board clonedList = new();
        foreach (KeyValuePair<string, ICreature> elem in _creaturesOnBoard)
        {
            clonedList.AddCreature(elem.Key, elem.Value.Clone());
        }

        return clonedList;
    }
}