using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureModifiers;

public sealed class MagicShield : BaseCreature, IModifier
{
    private readonly ICreature _creature;

    public bool Active { get; private set; } = true;

    public MagicShield(ICreature creature)
    {
        _creature = creature;
    }

    public override int Damage => _creature.Damage;

    public override int Health => _creature.Health;

    public override void Attack(ICreature creature)
    {
        _creature.Attack(creature);
    }

    public override void Receive(int damage)
    {
        if (Active)
        {
            Active = false;
            return;
        }

        _creature.Receive(damage);
    }

    public override ICreature Clone()
    {
        return new MagicShield(_creature.Clone());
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