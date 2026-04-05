using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public interface IModApplier
{
    ICreature Apply(ICreature creature, Func<ICreature, ICreature> func);
}