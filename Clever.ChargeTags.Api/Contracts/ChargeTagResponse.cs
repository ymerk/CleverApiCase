using Clever.ChargeTags.Domain;

namespace Clever.ChargeTags.Api.Contracts;

public sealed record ChargeTagResponse(
    string Id,
    string Status,
    string? UserId,
    DateTimeOffset CreatedAt)
{
    public static ChargeTagResponse From(ChargeTag tag) => new(tag.Id.Value, tag.Status.ToString(), tag.UserId, tag.CreatedAt);
}
