using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class CreatureBuilder : ICreatureBuilder
{
    private readonly ICreature _baseCreature;
    private readonly IModApplier _applierModSpell;
    private readonly List<Func<ICreature, ICreature>> _modSpells = new();
    private int? _damage;
    private int? _health;

    public CreatureBuilder(ICreature baseCreature, IModApplier applierModSpell)
    {
        _baseCreature = baseCreature;
        _applierModSpell = applierModSpell;
    }

    public ICreatureBuilder SetDamage(int damage)
    {
        _damage = damage;
        return this;
    }

    public ICreatureBuilder SetHealth(int health)
    {
        _health = health;
        return this;
    }

    public ICreatureBuilder AddModifier(Func<ICreature, ICreature> func)
    {
        _modSpells.Add(func);
        return this;
    }

    public ICreature Build()
    {
        ICreature creature = _baseCreature;

        if (_damage.HasValue && creature is BaseCreature baseCreature)
        {
            baseCreature.SetDamage(_damage.Value);
        }

        if (_health.HasValue && creature is BaseCreature baseCreature2)
        {
            baseCreature2.SetHealth(_health.Value);
        }

        foreach (Func<ICreature, ICreature> modifier in _modSpells)
        {
            creature = _applierModSpell.Apply(creature, modifier);
        }

        return creature;
    }

    public CreatureBuilder ModifyHealth(ICreature creature, int health)
    {
        ((BaseCreature)creature).SetHealth(health);
        return this;
    }

    public CreatureBuilder ModifyDamage(ICreature creature, int damage)
    {
        ((BaseCreature)creature).SetDamage(damage);
        return this;
    }
}
