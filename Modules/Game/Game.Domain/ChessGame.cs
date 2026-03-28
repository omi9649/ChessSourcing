using FluentResults;
using Game.Domain.Abstractions;
using Game.Domain.Enums;
using Game.Domain.Events;
using Game.Domain.Results;
using FluentResult = FluentResults.Result;

namespace Game.Domain;

public class ChessGame : AggregateRoot<ChessGameId>
{
    public PlayerId WhitePlayerId { get; private set; }

    public PlayerId BlackPlayerId { get; private set; }

    public Color CurrentTurn { get; private set; }

    public GameStatus Status { get; private set; }

    public GameResult? Result { get; private set; }

    public GameEndReason? EndReason { get; private set; }

    public int MoveNumber { get; private set; }

    public Color? PendingDrawOffer { get; private set; }

    private ChessGame() {}

    public static ChessGame Start(PlayerId whitePlayerId, PlayerId blackPlayerId)
    {
        var game = new ChessGame();

        game.RaiseEvent(new GameStarted(ChessGameId.New(), whitePlayerId, blackPlayerId));

        return game;
    }

    public FluentResult PlayMove(PlayerId playerId, Move move, PromotionPiece? promotionPiece) =>
        EnsureGameIsOngoing()
            .Bind(() => GetPlayerColor(playerId))
            .Bind(color => FluentResult.FailIf(color != CurrentTurn, ChessGameErrors.NotPlayersTurn))
            .Bind(() =>
            {
                RaiseEvent(new MovePlayed(Id, move, promotionPiece, MoveNumber + 1));
                return FluentResult.Ok();
            });

    public FluentResult Resign(PlayerId playerId) =>
        EnsureGameIsOngoing()
            .Bind(() => GetPlayerColor(playerId))
            .Bind(color =>
            {
                RaiseEvent(new PlayerResigned(Id, color));

                var result = color == Color.White 
                    ? GameResult.BlackWin 
                    : GameResult.WhiteWin;

                RaiseEvent(new GameEnded(Id, result, GameEndReason.Resignation));

                return FluentResult.Ok();
            });

    public FluentResult OfferDraw(PlayerId playerId) =>
        EnsureGameIsOngoing()
            .Bind(() => FluentResult.FailIf(PendingDrawOffer != null, ChessGameErrors.DrawOfferAlreadyPending))
            .Bind(() => GetPlayerColor(playerId))
            .Bind(color =>
            {
                RaiseEvent(new DrawOffered(Id, color));
                return FluentResult.Ok();
            });

    public FluentResult AcceptDraw(PlayerId playerId) =>
        EnsureGameIsOngoing()
            .Bind(() => FluentResult.FailIf(PendingDrawOffer == null, ChessGameErrors.NoPendingDrawOffer))
            .Bind(() => GetPlayerColor(playerId))
            .Bind(color =>
            {
                return FluentResult.FailIf(PendingDrawOffer != color, ChessGameErrors.CannotAcceptOwnDrawOffer)
                    .Bind(() =>
                    {
                        RaiseEvent(new DrawAggreed(Id));
                        RaiseEvent(new GameEnded(Id, GameResult.Draw, GameEndReason.Agreement));
                        return FluentResult.Ok();
                    });
            });

    public FluentResult DeclineDraw(PlayerId playerId) =>
        EnsureGameIsOngoing()
            .Bind(() => FluentResult.FailIf(PendingDrawOffer == null, ChessGameErrors.NoPendingDrawOffer))
            .Bind(() => GetPlayerColor(playerId))
            .Bind(color =>
            {
                return FluentResult.FailIf(PendingDrawOffer != color, ChessGameErrors.CannotAcceptOwnDrawOffer)
                    .Bind(() =>
                    {
                        RaiseEvent(new DrawDeclined(Id));
                        return FluentResult.Ok();
                    });
            });

    public FluentResult EndGame(GameResult result, GameEndReason reason) =>
        EnsureGameIsOngoing()
            .Bind(() =>
            {
                RaiseEvent(new GameEnded(Id, result, reason));
                return FluentResult.Ok();
            });

    protected override void Apply(Event @event)
    {
        switch (@event)
        {
            case GameStarted e:
                Apply(e);
                break;
            case MovePlayed e:
                Apply(e);
                break;
            case PlayerResigned e:
                Apply(e);
                break;
            case DrawOffered e:
                Apply(e);
                break;
            case DrawAggreed e:
                PendingDrawOffer = null;
                break;
            case DrawDeclined e:
                PendingDrawOffer = null;
                break;
            case GameEnded e:
                Apply(e);
                break;
        }
    }

    private void Apply(GameStarted @event)
    {
        Id = @event.GameId;
        WhitePlayerId = @event.WhitePlayerId;
        BlackPlayerId = @event.BlackPlayerId;
        CurrentTurn = Color.White;
        Status = GameStatus.Ongoing;
        MoveNumber = 0;
    }

    private void Apply(MovePlayed @event)
    {
        MoveNumber = @event.MoveNumber;
        CurrentTurn = CurrentTurn == Color.White 
            ? Color.Black 
            : Color.White;
        PendingDrawOffer = null;
    }

    private void Apply(PlayerResigned @event)
    {
        Status = GameStatus.Finished;
        Result = @event.Color == Color.White 
            ? GameResult.BlackWin
            : GameResult.WhiteWin;
        EndReason = GameEndReason.Resignation;
        PendingDrawOffer = null;
    }

    private void Apply(DrawOffered @event)
    {
        PendingDrawOffer = @event.Color;
    }

    private void Apply(GameEnded @event)
    {
        Status = GameStatus.Finished;
        Result = @event.Result;
        EndReason = @event.Reason;
    }

    private Result<Color> GetPlayerColor(PlayerId playerId)
    {
        if (playerId == WhitePlayerId)
        {
            return Color.White;
        }

        if (playerId == BlackPlayerId)
        {
            return Color.Black;
        }

        return FluentResult.Fail<Color>(ChessGameErrors.PlayerNotInGame);
    }

    private FluentResult EnsureGameIsOngoing() =>
        FluentResult.FailIf(Status != GameStatus.Ongoing, ChessGameErrors.GameNotOngoing);
}
