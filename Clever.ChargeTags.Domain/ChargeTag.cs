namespace Clever.ChargeTags.Domain;

public sealed class ChargeTag
{
    public ChargeTagId Id { get; }

    public ChargeTagStatus Status { get; private set; }

    public string? UserId { get; }

    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset? BlockedAt { get; private set; }
    public string? BlockedReason { get; private set; }
    public string? BlockedBy { get; private set; }

    private ChargeTag(
        ChargeTagId id,
        ChargeTagStatus status,
        string? userId,
        DateTimeOffset createdAt,
        DateTimeOffset? blockedAt,
        string? blockedReason,
        string? blockedBy)
    {
        Id = id;
        Status = status;
        UserId = userId;
        CreatedAt = createdAt;
        BlockedAt = blockedAt;
        BlockedReason = blockedReason;
        BlockedBy = blockedBy;
    }

    public static ChargeTag Create(ChargeTagId id, string? userId, DateTimeOffset createdAt) =>
        new(id, ChargeTagStatus.Active, userId, createdAt, null, null, null);

    public static ChargeTag Restore(
        ChargeTagId id,
        ChargeTagStatus status,
        string? userId,
        DateTimeOffset createdAt,
        DateTimeOffset? blockedAt,
        string? blockedReason,
        string? blockedBy) =>
        new(id, status, userId, createdAt, blockedAt, blockedReason, blockedBy);

    public bool CanCharge => Status == ChargeTagStatus.Active;

    public void Block(string reason, string blockedBy, DateTimeOffset at)
    {
        Status = ChargeTagStatus.Blocked;
        BlockedAt = at;
        BlockedReason = reason;
        BlockedBy = blockedBy;
    }

    public void Unblock()
    {
        Status = ChargeTagStatus.Active;
        BlockedAt = null;
        BlockedReason = null;
        BlockedBy = null;
    }
}
