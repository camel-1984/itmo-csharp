using Itmo.ObjectOrientedProgramming.Lab3.CreatureModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureSpells;

public sealed class ProtectionAmulet : BaseCreature, ISpell
{
    private readonly MagicShield _creature;

    public ProtectionAmulet(ICreature creature)
    {
        _creature = new MagicShield(creature);
    }

    public override void Attack(ICreature creature)
    {
        _creature.Attack(creature);
    }

    public override void Receive(int damage)
    {
        _creature.Receive(damage);
    }

    public override int Damage => _creature.Damage;

    public override int Health => _creature.Health;

    public override ICreature Clone()
    {
        return new ProtectionAmulet(_creature.Clone());
    }

    internal override void SetDamage(int damage)
    {
        _creature.SetDamage(damage);
    }

    internal override void SetHealth(int health)
    {
        _creature.SetHealth(health);
    }
}