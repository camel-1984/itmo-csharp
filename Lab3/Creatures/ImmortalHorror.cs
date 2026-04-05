namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public sealed class ImmortalHorror : BaseCreature
{
    private int _damage = 4;
    private int _health = 4;
    private bool _hasResurrected = false;

    public override int Damage => _damage;

    public override int Health => _health;

    public override void Receive(int damage)
    {
        base.Receive(damage);
        if (Health <= 0 && _hasResurrected == false)
        {
            SetHealth(1);
            _hasResurrected = true;
        }
    }

    public override ICreature Clone()
    {
        return new ImmortalHorror
        {
            _damage = Damage,
            _health = Health,
        };
    }

    internal override void SetDamage(int damage) => _damage = damage;

    internal override void SetHealth(int health) => _health = health;
}