using Game.Domain.Abstractions;
using Game.Domain.Enums;

namespace Game.Domain.Events;

public record MovePlayed(
    ChessGameId GameId, 
    Move Move, 
    PromotionPiece? PromotionPiece,
    int MoveNumber) 
    : Event(GameId);
