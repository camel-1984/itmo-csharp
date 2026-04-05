using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

public interface IFilter
{
    bool Filter(Message message);
}