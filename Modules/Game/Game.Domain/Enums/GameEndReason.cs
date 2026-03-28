namespace Game.Domain.Enums;

public enum GameEndReason
{
    Checkmate = 0,
    Stalemate = 1,
    Resignation = 2,
    Agreement = 3,
    InsufficientMaterial = 4,
    FiftyMoveRule = 5,
    ThreefoldRepetition = 6,
}
