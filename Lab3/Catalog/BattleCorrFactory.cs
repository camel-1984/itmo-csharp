using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class BattleCorrFactory : ICreatureFactory
{
    private readonly IModApplier _applier;

    public BattleCorrFactory(IModApplier applier)
    {
        _applier = applier;
    }

    public ICreatureBuilder CreateCreature()
    {
        return new CreatureBuilder(new BattleCorr(), _applier);
    }
}
