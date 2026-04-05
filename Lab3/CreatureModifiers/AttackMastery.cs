using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureModifiers;

public sealed class AttackMastery : BaseCreature, IModifier
{
    private readonly ICreature _creature;

    public AttackMastery(ICreature creature)
    {
        _creature = creature;
    }

    public override int Damage => _creature.Damage;

    public override int Health => _creature.Health;

    public override void Attack(ICreature creature)
    {
        _creature.Attack(creature);
        if (creature.Health > 0)
        {
            _creature.Attack(creature);
        }
    }

    public override void Receive(int damage)
    {
        _creature.Receive(damage);
    }

    public override ICreature Clone()
    {
        return new AttackMastery(_creature.Clone());
    }

    internal override void SetDamage(int damage)
    {
        if (_creature is BaseCreature baseCreature)
        {
            baseCreature.SetDamage(damage);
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