using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Loggers;

public sealed class ConsoleLogger : ILogger
{
    public void Log(Message message)
    {
        Console.WriteLine(message.Title);
        Console.WriteLine(message.Body);
    }
}