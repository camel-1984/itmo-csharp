using Itmo.ObjectOrientedProgramming.Lab3.CreatureModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public sealed class ModApplier : IModApplier
{
    public ICreature Apply(ICreature creature, Func<ICreature, ICreature> func)
    {
        ICreature result = func(creature);
        if (result is not IModifier)
        {
            throw new InvalidOperationException(
                "Only modifiers can be applied");
        }

        return result;
    }
}