using Game.Domain.Abstractions;

namespace Game.Domain.Events;

public record DrawDeclined(ChessGameId GameId) : Event(GameId);
