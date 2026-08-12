namespace Clever.ChargeTags.Api.Contracts;

public sealed record CreateChargeTagRequest(string Tag, string? UserId);
