using Clever.ChargeTags.Domain;

namespace Clever.ChargeTags.Tests;

public class ChargeTagTests
{
    private static readonly ChargeTagId Id = ChargeTagId.Parse("dk-0123456789-clever");

    [Fact]
    public void Create_NewTag_IsActiveAndCanCharge()
    {
        var tag = ChargeTag.Create(Id, userId: "user-123", createdAt: DateTimeOffset.UtcNow);

        Assert.Equal(ChargeTagStatus.Active, tag.Status);
        Assert.True(tag.CanCharge);
    }

    [Fact]
    public void Block_ActiveTag_CannotChargeAndRecordsAudit()
    {
        var tag = ChargeTag.Create(Id, userId: "user-123", createdAt: DateTimeOffset.UtcNow);
        var blockedAt = DateTimeOffset.UtcNow;

        tag.Block(reason: "Reported stolen", blockedBy: "support", at: blockedAt);

        Assert.Equal(ChargeTagStatus.Blocked, tag.Status);
        Assert.False(tag.CanCharge);
        Assert.Equal(blockedAt, tag.BlockedAt);
        Assert.Equal("Reported stolen", tag.BlockedReason);
        Assert.Equal("support", tag.BlockedBy);
    }

    [Fact]
    public void Unblock_BlockedTag_CanChargeAgainAndClearsAudit()
    {
        var tag = ChargeTag.Create(Id, userId: "user-123", createdAt: DateTimeOffset.UtcNow);
        tag.Block(reason: "Reported stolen", blockedBy: "support", at: DateTimeOffset.UtcNow);

        tag.Unblock();

        Assert.Equal(ChargeTagStatus.Active, tag.Status);
        Assert.True(tag.CanCharge);
        Assert.Null(tag.BlockedAt);
        Assert.Null(tag.BlockedReason);
        Assert.Null(tag.BlockedBy);
    }
}
