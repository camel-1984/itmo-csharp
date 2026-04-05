using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ImmortalHorrorFactory : ICreatureFactory
{
    private readonly IModApplier _applier;

    public ImmortalHorrorFactory(IModApplier applier)
    {
        _applier = applier;
    }

    public ICreatureBuilder CreateCreature()
    {
        return new CreatureBuilder(new ImmortalHorror(), _applier);
    }
}
