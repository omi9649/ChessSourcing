namespace Game.Domain;

public readonly record struct ChessGameId(Guid Id)
{
    public static ChessGameId New() => new(Guid.NewGuid());
}
