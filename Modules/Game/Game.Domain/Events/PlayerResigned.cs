using Game.Domain.Abstractions;
using Game.Domain.Enums;

namespace Game.Domain.Events;

public record PlayerResigned(ChessGameId GameId, Color Color) : Event(GameId);
