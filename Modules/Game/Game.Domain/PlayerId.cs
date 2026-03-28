namespace Game.Domain;

public readonly record struct PlayerId(Guid Id)
{
    public static PlayerId New() => new(Guid.NewGuid());
}
