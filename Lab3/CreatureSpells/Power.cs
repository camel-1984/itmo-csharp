using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureSpells;

public sealed class Power : BaseCreature, ISpell
{
    private readonly ICreature _creature;

    public Power(ICreature creature)
    {
        _creature = creature;
    }

    public override int Damage => _creature.Damage + 5;

    public override int Health => _creature.Health;

    public override ICreature Clone()
    {
        return new Power(_creature.Clone());
    }

    public override void Attack(ICreature creature)
    {
        _creature.Attack(creature);
    }

    public override void Receive(int damage)
    {
        _creature.Receive(damage);
    }

    internal override void SetDamage(int damage)
    {
        if (_creature is BaseCreature baseCreature)
        {
            baseCreature.SetDamage(damage - 5);
        }
    }

    internal override void SetHealth(int health)
    {
        if (_creature is BaseCreature baseCreature)
        {
            baseCreature.SetHealth(health);
        }
    }
}