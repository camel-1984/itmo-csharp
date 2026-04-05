using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureSpells;

public sealed class Endurance : BaseCreature, ISpell
{
    private readonly ICreature _creature;

    public Endurance(ICreature creature)
    {
        _creature = creature;
    }

    public override int Damage => _creature.Damage;

    public override int Health => _creature.Health + 5;

    public override ICreature Clone()
    {
        return new Endurance(_creature.Clone());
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
            baseCreature.SetDamage(damage);
        }
    }

    internal override void SetHealth(int health)
    {
        if (_creature is BaseCreature baseCreature)
        {
            baseCreature.SetHealth(health - 5);
        }
    }
}