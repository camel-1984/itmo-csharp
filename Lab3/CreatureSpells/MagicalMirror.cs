using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureSpells;

public sealed class MagicalMirror : BaseCreature, ISpell
{
    private readonly ICreature _creature;

    public MagicalMirror(ICreature creature)
    {
        _creature = creature;
    }

    public override int Damage => _creature.Health;

    public override int Health => _creature.Damage;

    public override ICreature Clone()
    {
        return new MagicalMirror(_creature.Clone());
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
            baseCreature.SetHealth(damage);
        }
    }

    internal override void SetHealth(int health)
    {
        if (_creature is BaseCreature baseCreature)
        {
            baseCreature.SetDamage(health);
        }
    }
}