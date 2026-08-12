using System.Collections.Concurrent;
using Clever.ChargeTags.Domain;

namespace Clever.ChargeTags.Infrastructure;

public sealed class InMemoryChargeTagRepository : IChargeTagRepository
{
    private readonly ConcurrentDictionary<ChargeTagId, ChargeTag> _tags = new();

    public Task<ChargeTag?> GetAsync(ChargeTagId id, CancellationToken ct = default)
    {
        _tags.TryGetValue(id, out var tag);
        return Task.FromResult(tag);
    }

    public Task AddAsync(ChargeTag tag, CancellationToken ct = default)
    {
        _tags[tag.Id] = tag;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(ChargeTag tag, CancellationToken ct = default)
    {
        _tags[tag.Id] = tag;
        return Task.CompletedTask;
    }
}
