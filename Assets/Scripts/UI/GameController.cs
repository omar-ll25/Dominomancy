using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] HandView handView;
    [SerializeField] BoardView boardView;
    [SerializeField] HudView hudView;
    [SerializeField] ActionBarView actionBar;
    [SerializeField] ErrorPanelView errorPanel;
    [SerializeField] RoundEndPanelView roundEndPanel;
    [SerializeField] Button domainsButton;
    [SerializeField] InfoPanelView domainsPanel;
    [SerializeField] int targetScore = DominomancyRules.DefaultTargetScore;

    readonly RoundTelemetry telemetry = new RoundTelemetry();
    IGameSession session;
    Tile selectedTile;
    bool flipped;
    string lastEvent;

    public int TargetScore => targetScore;

    void OnEnable()
    {
        handView.TileClicked += SelectTile;
        actionBar.MeditateClicked += Meditate;
        actionBar.PassClicked += Pass;
        actionBar.FlipClicked += Flip;
        actionBar.EndClicked += PlaySelectedTile;
        roundEndPanel.ContinueClicked += Continue;
        domainsButton.onClick.AddListener(domainsPanel.Show);
    }

    void OnDisable()
    {
        handView.TileClicked -= SelectTile;
        actionBar.MeditateClicked -= Meditate;
        actionBar.PassClicked -= Pass;
        actionBar.FlipClicked -= Flip;
        actionBar.EndClicked -= PlaySelectedTile;
        roundEndPanel.ContinueClicked -= Continue;
        domainsButton.onClick.RemoveListener(domainsPanel.Show);
    }

    public void BeginSession(IGameSession newSession)
    {
        EndSession();
        session = newSession;
        session.RoundStarted += OnRoundStarted;
        session.TurnStarted += OnTurnStarted;
        session.TilePlayed += OnTilePlayed;
        session.TileDrawn += OnTileDrawn;
        session.TurnPassed += OnTurnPassed;
        session.MoveRejected += OnMoveRejected;
        session.RoundEnded += OnRoundEnded;
    }

    public void EndSession()
    {
        if (session != null)
        {
            session.RoundStarted -= OnRoundStarted;
            session.TurnStarted -= OnTurnStarted;
            session.TilePlayed -= OnTilePlayed;
            session.TileDrawn -= OnTileDrawn;
            session.TurnPassed -= OnTurnPassed;
            session.MoveRejected -= OnMoveRejected;
            session.RoundEnded -= OnRoundEnded;
            session = null;
        }
        ResetScreen();
    }

    void OnRoundStarted()
    {
        ResetScreen();
        telemetry.StartRound(session.RoundNumber);
        domainsButton.gameObject.SetActive(true);
    }

    void ResetScreen()
    {
        lastEvent = null;
        ClearSelection();
        errorPanel.Hide();
        roundEndPanel.Hide();
        HideDomains();
    }

    void HideDomains()
    {
        domainsButton.gameObject.SetActive(false);
        domainsPanel.Hide();
    }

    void Continue()
    {
        session.Continue();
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
            errorPanel.Hide();
            session.Play(selectedTile.Id, end, flipped);
        }
    }

    void Meditate()
    {
        errorPanel.Hide();
        session.Meditate();
    }

    void Pass()
    {
        errorPanel.Hide();
        session.Pass();
    }

    void OnTurnStarted(int playerIndex)
    {
        telemetry.RecordTurn();
        ClearSelection();
        Refresh();
    }

    void OnTilePlayed(int playerIndex)
    {
        lastEvent = GameTexts.Played(playerIndex);
    }

    void OnTileDrawn(int playerIndex)
    {
        telemetry.RecordDraw(playerIndex);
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
        telemetry.RecordInvalidAttempt();
        errorPanel.Show(GameTexts.Error(result, session.Rules));
    }

    void OnRoundEnded(RoundResult result)
    {
        telemetry.EndRound(result);
        Debug.Log(telemetry.ToCsv());
        HideDomains();
        ClearSelection();
        Refresh();
        roundEndPanel.Show(result, session, telemetry);
    }

    void ClearSelection()
    {
        selectedTile = null;
        flipped = false;
    }

    void Refresh()
    {
        int rivalIndex = Match.PlayerCount - 1 - session.LocalPlayerIndex;
        handView.Show(session.LocalHand, selectedTile, flipped);
        boardView.Show(session.Board);
        hudView.Show(session, rivalIndex);
        hudView.ShowInfo(GetInfo());
        actionBar.Show(session, selectedTile != null);
    }

    string GetInfo()
    {
        if (selectedTile != null)
        {
            return session.Board.IsEmpty
                ? GameTexts.FirstTilePreview(selectedTile, flipped)
                : GameTexts.Preview(selectedTile, flipped);
        }
        bool isLocalTurn = session.CurrentPlayerIndex == session.LocalPlayerIndex;
        string prompt = isLocalTurn ? GameTexts.ChooseTile : GameTexts.WaitTurn;
        return lastEvent == null ? prompt : $"{lastEvent} {prompt}";
    }
}
