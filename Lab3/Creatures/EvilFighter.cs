namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public sealed class EvilFighter : BaseCreature
{
    private int _damage = 1;
    private int _health = 6;

    public override int Damage => _damage;

    public override int Health => _health;

    public override void Receive(int damage)
    {
        base.Receive(damage);
        SetDamage(Damage * 2);
    }

    public override ICreature Clone()
    {
        return new EvilFighter
        {
            _damage = Damage,
            _health = Health,
        };
    }

    internal override void SetDamage(int damage) => _damage = damage;

    internal override void SetHealth(int health) => _health = health;
}