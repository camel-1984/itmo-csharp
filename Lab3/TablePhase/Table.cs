using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureSpells;

namespace Itmo.ObjectOrientedProgramming.Lab3.TablePhase;

public class Table : ITable
{
    private const int MaxCreatures = 7;
    private readonly List<ICreature> _creatures = new();

    public void AddCreature(ICreature creature)
    {
        if (_creatures.Count >= MaxCreatures)
        {
            throw new InvalidOperationException($"Cannot add more than {MaxCreatures} creatures to the table");
        }

        ICreature prototype = creature.Clone();
        _creatures.Add(prototype);
    }

    public IReadOnlyList<ICreature> GetAttackingCreatures()
    {
        IReadOnlyList<ICreature> attackingCreatures = _creatures.Where(
            x => x.Health > 0 && x.Damage > 0).ToList();

        return attackingCreatures;
    }

    public IReadOnlyList<ICreature> GetReceivingCreatures()
    {
        IReadOnlyList<ICreature> receivingCreatures = _creatures.Where(
            x => x.Health > 0).ToList();

        return receivingCreatures;
    }

    public void ApplySpell(int creatureIndex, Func<ICreature, ICreature> spellFunc)
    {
        if (creatureIndex < 0 || creatureIndex >= _creatures.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(creatureIndex),
                $"Index must be between 0 and {_creatures.Count - 1}");
        }

        ICreature original = _creatures[creatureIndex];
        ICreature withSpell = spellFunc(original);

        if (withSpell is not ISpell)
        {
            throw new InvalidOperationException(
                "Only spells can be applied");
        }

        _creatures[creatureIndex] = withSpell;
    }

    public ITable Clone()
    {
        var clonedTable = new Table();
        foreach (ICreature i in _creatures)
        {
            clonedTable.AddCreature(i);
        }

        return clonedTable;
    }
}