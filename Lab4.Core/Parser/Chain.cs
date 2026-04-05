using Itmo.ObjectOrientedProgramming.Lab4.Core.Command;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class Chain
{
    private readonly SystemState _systemState;

    private readonly FileSystemDictionary _fileSystemDictionary;

    private readonly FileShowDictionary _fileShowDictionary;

    private readonly ITreeListStrategy _treeListStrategy;

    public ConnectParser ConnectParser { get; }

    public Chain(SystemState systemState, FileSystemDictionary fileSystemDictionary, FileShowDictionary fileShowDictionary, ITreeListStrategy treeListStrategy)
    {
        _systemState = systemState;
        _fileSystemDictionary = fileSystemDictionary;
        _fileShowDictionary = fileShowDictionary;
        _treeListStrategy = treeListStrategy;
        ConnectParser = new ConnectParser(_fileSystemDictionary, _systemState);
    }

    public void CreateChain()
    {
        var disconnectParser = new DisconnectParser(_systemState);
        var treeGoToParser = new TreeGoToParser(_systemState);
        var treeListParser = new TreeListParser(_systemState, _treeListStrategy);
        var fileShowParser = new FileShowParser(_systemState, _fileShowDictionary);
        var fileMoveParser = new FileMoveParser(_systemState);
        var fileCopyParser = new FileCopyParser(_systemState);
        var fileDeleteParser = new FileDeleteParser(_systemState);
        var fileRenameParser = new FileRenameParser(_systemState);

        ConnectParser.SetNext(disconnectParser);
        disconnectParser.SetNext(treeGoToParser);
        treeGoToParser.SetNext(treeListParser);
        treeListParser.SetNext(fileShowParser);
        fileShowParser.SetNext(fileMoveParser);
        fileMoveParser.SetNext(fileCopyParser);
        fileCopyParser.SetNext(fileDeleteParser);
        fileDeleteParser.SetNext(fileRenameParser);
    }
}