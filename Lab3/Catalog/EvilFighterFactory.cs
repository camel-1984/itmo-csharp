using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class EvilFighterFactory : ICreatureFactory
{
    private readonly IModApplier _applier;

    public EvilFighterFactory(IModApplier applier)
    {
        _applier = applier;
    }

    public ICreatureBuilder CreateCreature()
    {
        return new CreatureBuilder(new EvilFighter(), _applier);
    }
}
