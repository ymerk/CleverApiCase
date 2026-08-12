using Clever.ChargeTags.Domain;
using Microsoft.Data.Sqlite;

namespace Clever.ChargeTags.Infrastructure;

public sealed class SqliteChargeTagRepository(string connectionString) : IChargeTagRepository
{
    public async Task EnsureCreatedAsync(CancellationToken ct = default)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS charge_tags (
                id             TEXT PRIMARY KEY,
                status         TEXT NOT NULL,
                user_id        TEXT NULL,
                created_at     TEXT NOT NULL,
                blocked_at     TEXT NULL,
                blocked_reason TEXT NULL,
                blocked_by     TEXT NULL
            );
            """;
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task<ChargeTag?> GetAsync(ChargeTagId id, CancellationToken ct = default)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT id, status, user_id, created_at, blocked_at, blocked_reason, blocked_by
            FROM charge_tags
            WHERE id = @id;
            """;
        command.Parameters.AddWithValue("@id", id.Value);

        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            return null;
        }

        return ChargeTag.Restore(
            id: ChargeTagId.Parse(reader.GetString(0)),
            status: Enum.Parse<ChargeTagStatus>(reader.GetString(1)),
            userId: reader.IsDBNull(2) ? null : reader.GetString(2),
            createdAt: DateTimeOffset.Parse(reader.GetString(3)),
            blockedAt: reader.IsDBNull(4) ? null : DateTimeOffset.Parse(reader.GetString(4)),
            blockedReason: reader.IsDBNull(5) ? null : reader.GetString(5),
            blockedBy: reader.IsDBNull(6) ? null : reader.GetString(6));
    }

    public async Task AddAsync(ChargeTag tag, CancellationToken ct = default)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO charge_tags (id, status, user_id, created_at, blocked_at, blocked_reason, blocked_by)
            VALUES (@id, @status, @user_id, @created_at, @blocked_at, @blocked_reason, @blocked_by);
            """;
        BindTag(command, tag);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateAsync(ChargeTag tag, CancellationToken ct = default)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE charge_tags
            SET status = @status,
                user_id = @user_id,
                blocked_at = @blocked_at,
                blocked_reason = @blocked_reason,
                blocked_by = @blocked_by
            WHERE id = @id;
            """;
        BindTag(command, tag);
        await command.ExecuteNonQueryAsync(ct);
    }

    private static void BindTag(SqliteCommand command, ChargeTag tag)
    {
        command.Parameters.AddWithValue("@id", tag.Id.Value);
        command.Parameters.AddWithValue("@status", tag.Status.ToString());
        command.Parameters.AddWithValue("@user_id", (object?)tag.UserId ?? DBNull.Value);
        command.Parameters.AddWithValue("@created_at", tag.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("@blocked_at", (object?)tag.BlockedAt?.ToString("O") ?? DBNull.Value);
        command.Parameters.AddWithValue("@blocked_reason", (object?)tag.BlockedReason ?? DBNull.Value);
        command.Parameters.AddWithValue("@blocked_by", (object?)tag.BlockedBy ?? DBNull.Value);
    }
}
