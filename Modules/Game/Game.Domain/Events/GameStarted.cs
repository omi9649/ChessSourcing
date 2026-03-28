using Game.Domain.Abstractions;

namespace Game.Domain.Events;

public record GameStarted(ChessGameId GameId, PlayerId WhitePlayerId, PlayerId BlackPlayerId) : Event(GameId);
