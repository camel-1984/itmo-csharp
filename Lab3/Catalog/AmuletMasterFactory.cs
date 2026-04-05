using Itmo.ObjectOrientedProgramming.Lab3.CreatureModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class AmuletMasterFactory : ICreatureFactory
{
    private readonly IModApplier _applier;

    public AmuletMasterFactory(IModApplier applier)
    {
        _applier = applier;
    }

    public ICreatureBuilder CreateCreature()
    {
        return new CreatureBuilder(new AmuletMaster(), _applier)
        .AddModifier(c => new AttackMastery(c)).AddModifier(c => new MagicShield(c));
    }
}