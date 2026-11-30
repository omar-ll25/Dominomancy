using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] HandView handView;
    [SerializeField] BoardView boardView;
    [SerializeField] HudView hudView;
    [SerializeField] ActionBarView actionBar;
    [SerializeField] ErrorPanelView errorPanel;
    [SerializeField] RoundEndPanelView roundEndPanel;
    [SerializeField] int targetScore = DominomancyRules.DefaultTargetScore;

    Match match;
    Tile selectedTile;
    bool flipped;
    string lastEvent;

    int LocalPlayerIndex => match.CurrentPlayerIndex;

    void OnEnable()
    {
        handView.TileClicked += SelectTile;
        actionBar.MeditateClicked += Meditate;
        actionBar.PassClicked += Pass;
        actionBar.FlipClicked += Flip;
        actionBar.EndClicked += PlaySelectedTile;
        roundEndPanel.ContinueClicked += Continue;
    }

    void OnDisable()
    {
        handView.TileClicked -= SelectTile;
        actionBar.MeditateClicked -= Meditate;
        actionBar.PassClicked -= Pass;
        actionBar.FlipClicked -= Flip;
        actionBar.EndClicked -= PlaySelectedTile;
        roundEndPanel.ContinueClicked -= Continue;
    }

    void Start()
    {
        StartMatch();
    }

    void StartMatch()
    {
        match = new Match(new DominomancyRules(targetScore));
        Observe(match);
        StartRound();
    }

    void Observe(Match observed)
    {
        observed.TurnStarted += OnTurnStarted;
        observed.TilePlayed += OnTilePlayed;
        observed.TileDrawn += OnTileDrawn;
        observed.TurnPassed += OnTurnPassed;
        observed.MoveRejected += OnMoveRejected;
        observed.RoundEnded += OnRoundEnded;
    }

    void StartRound()
    {
        lastEvent = null;
        errorPanel.Hide();
        roundEndPanel.Hide();
        match.StartRound();
    }

    void Continue()
    {
        if (match.IsOver)
        {
            StartMatch();
        }
        else
        {
            StartRound();
        }
    }

    void SelectTile(Tile tile)
    {
        flipped = tile == selectedTile && !flipped;
        selectedTile = tile;
        errorPanel.Hide();
        Refresh();
    }

    void Flip()
    {
        flipped = !flipped;
        Refresh();
    }

    void PlaySelectedTile(BoardEnd end)
    {
        if (selectedTile != null)
        {
            Send(new PlayTileCommand(LocalPlayerIndex, selectedTile.Id, end, flipped));
        }
    }

    void Meditate()
    {
        Send(new MeditateCommand(LocalPlayerIndex));
    }

    void Pass()
    {
        Send(new PassCommand(LocalPlayerIndex));
    }

    void Send(IGameCommand command)
    {
        errorPanel.Hide();
        match.Execute(command);
    }

    void OnTurnStarted(int playerIndex)
    {
        ClearSelection();
        Refresh();
    }

    void OnTilePlayed(int playerIndex)
    {
        lastEvent = GameTexts.Played(playerIndex);
    }

    void OnTileDrawn(int playerIndex)
    {
        lastEvent = GameTexts.Meditated(playerIndex);
        ClearSelection();
        Refresh();
    }

    void OnTurnPassed(int playerIndex)
    {
        lastEvent = GameTexts.Passed(playerIndex);
    }

    void OnMoveRejected(MoveResult result)
    {
        errorPanel.Show(GameTexts.Error(result, match.Rules));
    }

    void OnRoundEnded(RoundResult result)
    {
        ClearSelection();
        Refresh();
        roundEndPanel.Show(result, match);
    }

    void ClearSelection()
    {
        selectedTile = null;
        flipped = false;
    }

    void Refresh()
    {
        int rivalIndex = Match.PlayerCount - 1 - LocalPlayerIndex;
        handView.Show(match.GetPlayer(LocalPlayerIndex).Hand, selectedTile, flipped);
        boardView.Show(match.Board);
        hudView.Show(match, rivalIndex);
        hudView.ShowInfo(GetInfo());
        actionBar.Show(match, selectedTile != null);
    }

    string GetInfo()
    {
        if (selectedTile != null)
        {
            return match.Board.IsEmpty
                ? GameTexts.FirstTilePreview(selectedTile, flipped)
                : GameTexts.Preview(selectedTile, flipped);
        }
        return lastEvent == null ? GameTexts.ChooseTile : $"{lastEvent} {GameTexts.ChooseTile}";
    }
}
