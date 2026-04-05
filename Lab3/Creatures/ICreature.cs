namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature : IPrototype<ICreature>
{
    int Damage { get; }

    int Health { get; }

    void Attack(ICreature creature);

    void Receive(int damage);
}