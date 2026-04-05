using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.TablePhase;

public interface ITable : IPrototype<ITable>
{
    void AddCreature(ICreature creature);

    IReadOnlyList<ICreature> GetAttackingCreatures();

    IReadOnlyList<ICreature> GetReceivingCreatures();

    void ApplySpell(int creatureIndex, Func<ICreature, ICreature> spellFunc);
}