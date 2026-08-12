using Clever.ChargeTags.Api.Contracts;
using Clever.ChargeTags.Domain;

namespace Clever.ChargeTags.Api;

public static class ChargeTagEndpoints
{
    public static RouteGroupBuilder MapChargeTagEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/charge-tags");

        group.MapPost("/", CreateAsync);
        group.MapGet("/verify", VerifyAsync);
        group.MapPost("/{id}/block", BlockAsync);
        group.MapPost("/{id}/unblock", UnblockAsync);

        return group;
    }

    // Create
    private static async Task<IResult> CreateAsync(CreateChargeTagRequest request, IChargeTagRepository repository, TimeProvider clock, CancellationToken ct)
    {
        if (!ChargeTagId.TryParse(request.Tag, out var id))
        {
            return Results.Problem(
                detail: $"'{request.Tag}' er ikke et gyldigt ladebrik-id. Format: dk-<10 cifre>-clever.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var existing = await repository.GetAsync(id, ct);
        if (existing is not null)
        {
            return Results.Ok(ChargeTagResponse.From(existing));
        }

        var tag = ChargeTag.Create(id, request.UserId, clock.GetUtcNow());
        await repository.AddAsync(tag, ct);

        return Results.Created($"/charge-tags/{tag.Id.Value}", ChargeTagResponse.From(tag));
    }

    // Verify
    private static async Task<IResult> VerifyAsync(string id, IChargeTagRepository repository, CancellationToken ct)
    {
        if (!ChargeTagId.TryParse(id, out var tagId))
        {
            return Results.Problem(
                detail: $"'{id}' er ikke et gyldigt ladebrik-id. Format: dk-<10 cifre>-clever.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var tag = await repository.GetAsync(tagId, ct);
        var canCharge = tag?.CanCharge ?? false;

        return Results.Ok(new VerifyChargeTagResponse(canCharge));
    }

    // Block
    private static async Task<IResult> BlockAsync(string id, BlockChargeTagRequest request, IChargeTagRepository repository, TimeProvider clock, CancellationToken ct)
    {
        if (!ChargeTagId.TryParse(id, out var tagId))
        {
            return Results.Problem(
                detail: $"'{id}' er ikke et gyldigt ladebrik-id. Format: dk-<10 cifre>-clever.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var tag = await repository.GetAsync(tagId, ct);
        if (tag is null)
        {
            return Results.Problem(
                detail: $"Ladebrik '{id}' findes ikke.",
                statusCode: StatusCodes.Status404NotFound);
        }

        tag.Block(request.Reason, request.BlockedBy, clock.GetUtcNow());
        await repository.UpdateAsync(tag, ct);

        return Results.Ok(ChargeTagResponse.From(tag));
    }

    // Unblock
    private static async Task<IResult> UnblockAsync(string id, IChargeTagRepository repository, CancellationToken ct)
    {
        if (!ChargeTagId.TryParse(id, out var tagId))
        {
            return Results.Problem(
                detail: $"'{id}' er ikke et gyldigt ladebrik-id. Format: dk-<10 cifre>-clever.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var tag = await repository.GetAsync(tagId, ct);
        if (tag is null)
        {
            return Results.Problem(
                detail: $"Ladebrik '{id}' findes ikke.",
                statusCode: StatusCodes.Status404NotFound);
        }

        tag.Unblock();
        await repository.UpdateAsync(tag, ct);

        return Results.Ok(ChargeTagResponse.From(tag));
    }
}
