using Game.Infrastructure.DataSource;
using Microsoft.Extensions.Hosting;

namespace Game.Infrastructure.EventStore;

internal sealed class GameEventStoreInitializer(GameDataSource dataSource) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        const string sql = 
            """
            CREATE SCHEMA IF NOT EXISTS game;

            CREATE TABLE IF NOT EXISTS game.streams (
                id          UUID            NOT NULL PRIMARY KEY,
                version     BIGINT          NOT NULL
            );

            CREATE TABLE IF NOT EXISTS game.events (
                id          UUID            NOT NULL PRIMARY KEY,
                data        JSONB           NOT NULL,
                stream_id   UUID            NOT NULL,
                type        TEXT            NOT NULL,
                version     BIGINT          NOT NULL,
                created_at  TIMESTAMPTZ     NOT NULL DEFAULT NOW(),
                FOREIGN KEY (stream_id) REFERENCES game.streams (id),
                CONSTRAINT unique_stream_version UNIQUE (stream_id, version)
            );

            CREATE OR REPLACE FUNCTION game.append_event(
                p_id UUID,
                p_data JSONB,
                p_type TEXT,
                p_stream_id UUID,
                p_expected_version BIGINT DEFAULT NULL
            ) RETURNS BOOLEAN
            LANGUAGE plpgsql
            AS $$
            DECLARE
                stream_version BIGINT;
            BEGIN
                SELECT version INTO stream_version FROM game.streams WHERE id = p_stream_id FOR UPDATE;

                IF stream_version IS NULL THEN
                    INSERT INTO game.streams (id, version) VALUES (p_stream_id, 0);
                    stream_version := 0;
                END IF;

                IF p_expected_version IS NOT NULL AND stream_version <> p_expected_version THEN
                    RETURN FALSE;
                END IF;

                INSERT INTO game.events (id, data, type, stream_id, version)
                VALUES (p_id, p_data, p_type, p_stream_id, stream_version + 1);

                UPDATE game.streams SET version = stream_version + 1 WHERE id = p_stream_id;

                RETURN TRUE;
            END;
            $$;
            """;

        await using var connection = await dataSource.Value.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
