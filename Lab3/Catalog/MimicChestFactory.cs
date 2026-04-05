using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MimicChestFactory : ICreatureFactory
{
    private readonly IModApplier _applier;

    public MimicChestFactory(IModApplier applier)
    {
        _applier = applier;
    }

    public ICreatureBuilder CreateCreature()
    {
        return new CreatureBuilder(new MimicChest(), _applier);
    }
}
