using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees;

public sealed class ArchiveAddressee : IAddressee
{
    private readonly IArchiver _archiver;

    public ArchiveAddressee(IArchiver archiver)
    {
        _archiver = archiver;
    }

    public void Receive(Message message)
    {
        _archiver.Archive(message);
    }
}