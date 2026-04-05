namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public sealed class AmuletMaster : BaseCreature
{
    private int _damage = 5;
    private int _health = 2;

    public override int Damage => _damage;

    public override int Health => _health;

    public override ICreature Clone()
    {
        return new AmuletMaster
        {
            _damage = Damage,
            _health = Health,
        };
    }

    internal override void SetDamage(int damage) => _damage = damage;

    internal override void SetHealth(int health) => _health = health;
}
