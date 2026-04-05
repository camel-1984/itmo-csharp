namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public sealed class CreatureCatalog
{
    private readonly Dictionary<string, ICreatureFactory> _catalog = new();

    public CreatureCatalog()
    {
        IModApplier applier = new ModApplier();
        _catalog.Add("AmuletMaster", new AmuletMasterFactory(applier));
        _catalog.Add("BattleCorr", new BattleCorrFactory(applier));
        _catalog.Add("EvilFighter", new EvilFighterFactory(applier));
        _catalog.Add("ImmortalHorror", new ImmortalHorrorFactory(applier));
        _catalog.Add("MimicChest", new MimicChestFactory(applier));
    }

    public ICreatureFactory GetCreatureFactory(string creature)
    {
        if (_catalog.ContainsKey(creature))
        {
            return _catalog[creature];
        }

        throw new Exception("no such creature");
    }
}
