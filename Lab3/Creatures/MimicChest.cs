namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public sealed class MimicChest : BaseCreature
{
    private int _damage = 1;
    private int _health = 1;

    public override int Damage => _damage;

    public override int Health => _health;

    public override void Attack(ICreature creature)
    {
        SetDamage(Math.Max(Damage, creature.Damage));
        SetHealth(Math.Max(Health, creature.Health));
        base.Attack(creature);
    }

    public override ICreature Clone()
    {
        return new MimicChest
        {
            _damage = Damage,
            _health = Health,
        };
    }

    internal override void SetDamage(int damage) => _damage = damage;

    internal override void SetHealth(int health) => _health = health;
}