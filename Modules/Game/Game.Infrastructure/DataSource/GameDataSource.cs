using Npgsql;

namespace Game.Infrastructure.DataSource;

internal sealed class GameDataSource(NpgsqlDataSource dataSource) : IAsyncDisposable
{
    public NpgsqlDataSource Value { get; } = dataSource;

    public ValueTask DisposeAsync() => Value.DisposeAsync();
}
