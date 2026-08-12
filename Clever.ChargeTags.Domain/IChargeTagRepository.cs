namespace Clever.ChargeTags.Domain;

public interface IChargeTagRepository
{
    Task<ChargeTag?> GetAsync(ChargeTagId id, CancellationToken ct = default);

    Task AddAsync(ChargeTag tag, CancellationToken ct = default);

    Task UpdateAsync(ChargeTag tag, CancellationToken ct = default);
}
