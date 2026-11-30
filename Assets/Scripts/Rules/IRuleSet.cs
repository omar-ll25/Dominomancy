using System.Collections.Generic;

public interface IRuleSet
{
    int HandSize { get; }
    int TargetScore { get; }
    List<Tile> CreateTiles();
    bool Beats(Domain attacker, Domain defender);
    List<Dominance> GetCounters(Domain defender);
}
