using System.Collections.Generic;

public class DominomancyRules : IRuleSet
{
    public const int DefaultHandSize = 6;
    public const int DefaultTargetScore = 10;

    public static readonly Domain[] AllDomains =
    {
        Domain.Fire,
        Domain.Air,
        Domain.Electricity,
        Domain.Water,
        Domain.Light,
        Domain.Darkness
    };

    static readonly Dominance[] Dominances =
    {
        new Dominance(Domain.Fire, Domain.Darkness, "la llama ilumina la noche"),
        new Dominance(Domain.Air, Domain.Electricity, "el viento disipa la carga"),
        new Dominance(Domain.Electricity, Domain.Light, "la tormenta eléctrica oculta el sol"),
        new Dominance(Domain.Water, Domain.Fire, "el agua apaga el fuego"),
        new Dominance(Domain.Light, Domain.Water, "la luz evapora el agua"),
        new Dominance(Domain.Light, Domain.Darkness, "la luz disipa la sombra"),
        new Dominance(Domain.Darkness, Domain.Air, "la bruma negra sofoca el viento"),
        new Dominance(Domain.Darkness, Domain.Light, "la noche eclipsa al sol")
    };

    static readonly Domain[] ExtraDoubles =
    {
        Domain.Light,
        Domain.Light,
        Domain.Darkness,
        Domain.Darkness
    };

    public int HandSize => DefaultHandSize;
    public int TargetScore { get; }

    public DominomancyRules(int targetScore = DefaultTargetScore)
    {
        TargetScore = targetScore;
    }

    public List<Tile> CreateTiles()
    {
        List<Tile> tiles = new List<Tile>();
        AddBaseTiles(tiles);
        AddExtraDoubles(tiles);
        return tiles;
    }

    public bool Beats(Domain attacker, Domain defender)
    {
        foreach (Dominance dominance in Dominances)
        {
            if (dominance.winner == attacker && dominance.loser == defender)
            {
                return true;
            }
        }
        return false;
    }

    public List<Dominance> GetCounters(Domain defender)
    {
        List<Dominance> counters = new List<Dominance>();
        foreach (Dominance dominance in Dominances)
        {
            if (dominance.loser == defender)
            {
                counters.Add(dominance);
            }
        }
        return counters;
    }

    void AddBaseTiles(List<Tile> tiles)
    {
        for (int i = 0; i < AllDomains.Length; i++)
        {
            for (int j = i; j < AllDomains.Length; j++)
            {
                tiles.Add(new Tile(tiles.Count, AllDomains[i], AllDomains[j]));
            }
        }
    }

    void AddExtraDoubles(List<Tile> tiles)
    {
        foreach (Domain domain in ExtraDoubles)
        {
            tiles.Add(new Tile(tiles.Count, domain, domain));
        }
    }
}
