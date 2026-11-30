using System.Collections.Generic;

public static class GameTexts
{
    public const string Next = "Siguiente";
    public const string Close = "Cerrar";
    public const string NextRound = "Siguiente ronda";
    public const string NewMatch = "Nueva partida";
    public const string DrawnRound = "Ronda empatada";
    public const string ChooseTile = "Elige una ficha de tu mano.";
    public const string WaitTurn = "Espera tu turno.";
    public const string Connecting = "Conectando...";
    public const string WaitingRival = "Esperando rival...";
    public const string RivalLeft = "El rival se desconectó.";
    public const string ConnectionFailed = "No se pudo conectar con el servidor.";
    public const string MissingAppId = "Falta el App ID de Photon.";

    static readonly Dictionary<Domain, string> DomainNames = new Dictionary<Domain, string>
    {
        { Domain.Fire, "Fuego" },
        { Domain.Air, "Aire" },
        { Domain.Electricity, "Electricidad" },
        { Domain.Water, "Agua" },
        { Domain.Light, "Luz" },
        { Domain.Darkness, "Oscuridad" }
    };

    static readonly Dictionary<MoveError, string> ErrorMessages = new Dictionary<MoveError, string>
    {
        { MoveError.None, "" },
        { MoveError.NotYourTurn, "No es tu turno." },
        { MoveError.TileNotInHand, "Esa ficha no está en tu mano." },
        { MoveError.MustMeditateFirst, "Antes de pasar tienes que meditar." },
        { MoveError.AlreadyMeditated, "Ya meditaste en este turno." },
        { MoveError.PoolEmpty, "El pozo está vacío: ya no puedes meditar." },
        { MoveError.NoActiveRound, "No hay una ronda en curso." },
        { MoveError.RoundInProgress, "La ronda ya está en curso." },
        { MoveError.MatchOver, "La partida ya terminó." }
    };

    public static string[] TutorialPages(int targetScore)
    {
        return new[]
        {
            "Objetivo: quédate sin fichas antes que tu rival.",
            "Cada mitad de ficha es un dominio. Solo puedes conectar una ficha si su dominio vence al dominio expuesto.",
            "En tu turno: juega una ficha (elígela, gírala si quieres y elige el extremo) o medita para robar una. Solo puedes pasar después de meditar o si el pozo está vacío.",
            $"Fin de ronda: gana quien se queda sin fichas y anota las fichas del rival; si se tranca, gana quien tenga menos y anota la diferencia. La partida es a {targetScore} puntos."
        };
    }

    public static string DomainName(Domain domain)
    {
        return DomainNames[domain];
    }

    public static string DominanceList(IRuleSet rules)
    {
        List<string> lines = new List<string>();
        foreach (Domain winner in DominomancyRules.AllDomains)
        {
            lines.Add($"{DomainName(winner)} vence a {Victims(winner, rules)}");
        }
        return string.Join("\n", lines);
    }

    static string Victims(Domain winner, IRuleSet rules)
    {
        List<string> victims = new List<string>();
        foreach (Domain loser in DominomancyRules.AllDomains)
        {
            if (rules.Beats(winner, loser))
            {
                victims.Add(DomainName(loser));
            }
        }
        return string.Join(" y a ", victims);
    }

    public static string Error(MoveResult result, IRuleSet rules)
    {
        return result.Error == MoveError.DoesNotBeat
            ? DoesNotBeat(result, rules)
            : ErrorMessages[result.Error];
    }

    public static string PlayerName(int playerIndex)
    {
        return $"Jugador {playerIndex + 1}";
    }

    public static string RoundInfo(IGameSession session)
    {
        return $"Ronda {session.RoundNumber} · Meta: {session.Rules.TargetScore}";
    }

    public static string Points(int points)
    {
        return points == 1 ? "1 punto" : $"{points} puntos";
    }

    public static string Turn(IGameSession session)
    {
        string player = PlayerName(session.CurrentPlayerIndex);
        bool isOwnTurn = session.CurrentPlayerIndex == session.LocalPlayerIndex;
        return isOwnTurn ? $"Tu turno · {player}" : $"Turno del {player}";
    }

    public static string Disconnected(string cause)
    {
        return $"Se perdió la conexión ({cause}).";
    }

    public static string JoinFailed(string reason)
    {
        return $"No se pudo entrar a una sala ({reason}).";
    }

    public static string LeftEnd(Board board)
    {
        return End("Izquierda", board, BoardEnd.Left);
    }

    public static string RightEnd(Board board)
    {
        return End("Derecha", board, BoardEnd.Right);
    }

    public static string FirstTilePreview(Tile tile, bool flipped)
    {
        string left = DomainNames[tile.GetConnectingSide(flipped)];
        string right = DomainNames[tile.GetExposedSide(flipped)];
        return $"Izquierda: {left} · Derecha: {right}";
    }

    public static string Preview(Tile tile, bool flipped)
    {
        string connecting = DomainNames[tile.GetConnectingSide(flipped)];
        string exposed = DomainNames[tile.GetExposedSide(flipped)];
        return $"Conecta: {connecting} · Queda expuesto: {exposed}";
    }

    public static string Played(int playerIndex)
    {
        return $"{PlayerName(playerIndex)} colocó una ficha.";
    }

    public static string Meditated(int playerIndex)
    {
        return $"{PlayerName(playerIndex)} meditó: puede jugar o pasar.";
    }

    public static string Passed(int playerIndex)
    {
        return $"{PlayerName(playerIndex)} pasó.";
    }

    public static string RoundTitle(RoundResult result, bool isMatchOver)
    {
        if (result.IsDraw)
        {
            return DrawnRound;
        }
        string prize = isMatchOver ? "la partida" : "la ronda";
        return $"¡{PlayerName(result.WinnerIndex)} gana {prize}!";
    }

    public static string RoundDetail(RoundResult result, IGameSession session)
    {
        string score = $"Marcador: {session.GetScore(0)} - {session.GetScore(1)}";
        return $"{Reason(result)}\n{score}";
    }

    public static string RoundStats(RoundTelemetry telemetry)
    {
        int seconds = telemetry.DurationSeconds;
        string duration = $"{(seconds / 60).ToString("00")}:{(seconds % 60).ToString("00")}";
        return $"Turnos: {telemetry.Turns} · Meditaciones: {telemetry.TotalDraws} · Jugadas inválidas: {telemetry.InvalidAttempts} · Duración: {duration}";
    }

    static string DoesNotBeat(MoveResult result, IRuleSet rules)
    {
        string attacker = DomainNames[result.AttackingDomain];
        string defender = DomainNames[result.ExposedDomain];
        List<string> options = new List<string>();
        foreach (Dominance counter in rules.GetCounters(result.ExposedDomain))
        {
            options.Add($"{DomainNames[counter.winner]} ({counter.phrase})");
        }
        string verb = options.Count == 1 ? "vence" : "vencen";
        return $"{attacker} no vence a {defender}: solo {string.Join(" o ", options)} {verb} a {defender}.";
    }

    static string Reason(RoundResult result)
    {
        if (result.IsDraw)
        {
            return "Juego trancado con las mismas fichas: nadie suma puntos.";
        }
        string cause = result.IsBlocked
            ? "Juego trancado: gana quien tiene menos fichas."
            : "Se quedó sin fichas.";
        return $"{cause}\nSuma {Points(result.Points)}.";
    }

    static string End(string name, Board board, BoardEnd end)
    {
        return board.IsEmpty ? name : $"{name}: {DomainNames[board.GetExposedDomain(end)]}";
    }
}
