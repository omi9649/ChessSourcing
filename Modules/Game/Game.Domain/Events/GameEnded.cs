using Game.Domain.Abstractions;
using Game.Domain.Enums;

namespace Game.Domain.Events;

public record GameEnded(ChessGameId GameId, GameResult Result, GameEndReason Reason) : Event(GameId);
