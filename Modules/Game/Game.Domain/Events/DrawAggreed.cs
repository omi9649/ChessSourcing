using Game.Domain.Abstractions;

namespace Game.Domain.Events;

public record DrawAggreed(ChessGameId GameId) : Event(GameId);
