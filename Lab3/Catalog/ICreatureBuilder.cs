using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public interface ICreatureBuilder
{
    ICreatureBuilder SetDamage(int damage);

    ICreatureBuilder SetHealth(int health);

    ICreatureBuilder AddModifier(Func<ICreature, ICreature> func);

    ICreature Build();

    CreatureBuilder ModifyHealth(ICreature creature, int health);

    CreatureBuilder ModifyDamage(ICreature creature, int damage);
}
