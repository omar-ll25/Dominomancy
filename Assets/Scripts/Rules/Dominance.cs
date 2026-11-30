public class Dominance
{
    public readonly Domain winner;
    public readonly Domain loser;
    public readonly string phrase;

    public Dominance(Domain winner, Domain loser, string phrase)
    {
        this.winner = winner;
        this.loser = loser;
        this.phrase = phrase;
    }
}
