using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifiers;

public sealed class SoundNotifier : INotifier
{
    public void Notify()
    {
        Console.Beep();
    }
}