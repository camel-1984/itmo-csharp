namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class BaseCreature : ICreature
{
    public abstract int Damage { get; }

    public abstract int Health { get; }

    public virtual void Attack(ICreature creature)
    {
        creature.Receive(Damage);
    }

    public virtual void Receive(int damage)
    {
        SetHealth(Health - damage);
    }

    public abstract ICreature Clone();

    internal abstract void SetDamage(int damage);

    internal abstract void SetHealth(int health);
}