namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public sealed class BattleCorr : BaseCreature
{
    private int _damage = 2;
    private int _health = 4;

    public override int Damage => _damage;

    public override int Health => _health;

    public override void Attack(ICreature creature)
    {
        SetDamage(Damage + 2);
        base.Attack(creature);
    }

    public override ICreature Clone()
    {
        return new BattleCorr
        {
            _damage = Damage,
            _health = Health,
        };
    }

    internal override void SetDamage(int damage) => _damage = damage;

    internal override void SetHealth(int health) => _health = health;
}
