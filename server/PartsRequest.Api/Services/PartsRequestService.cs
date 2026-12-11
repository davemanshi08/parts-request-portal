using Microsoft.EntityFrameworkCore;
using PartsRequest.Api.Contracts;
using PartsRequest.Api.Data;
using PartsRequest.Api.Domain;

namespace PartsRequest.Api.Services;

public interface IPartsRequestService
{
    Task<IReadOnlyList<PartsRequestDto>> ListAsync(RequestStatus? status, CancellationToken ct);
    Task<PartsRequestDto> CreateAsync(CreatePartsRequestDto dto, CancellationToken ct);
    Task<PartsRequestDto?> ChangeStatusAsync(int id, RequestStatus next, CancellationToken ct);
}

public sealed class PartsRequestService(PartsDbContext db, TimeProvider clock) : IPartsRequestService
{
    public async Task<IReadOnlyList<PartsRequestDto>> ListAsync(RequestStatus? status, CancellationToken ct)
    {
        var query = db.PartsRequests.AsNoTracking();
        if (status is not null) query = query.Where(r => r.Status == status);
        var rows = await query.OrderByDescending(r => r.UpdatedAtUtc).Take(500).ToListAsync(ct);
        return rows.Select(PartsRequestDto.From).ToList();
    }

    public async Task<PartsRequestDto> CreateAsync(CreatePartsRequestDto dto, CancellationToken ct)
    {
        var partNumber = dto.PartNumber.Trim().ToUpperInvariant();
        var onHand = await db.Inventory.Where(i => i.PartNumber == partNumber)
            .Select(i => (int?)i.OnHand).FirstOrDefaultAsync(ct) ?? 0;
        var now = clock.GetUtcNow().UtcDateTime;

        var entity = new PartsRequestEntity
        {
            PartNumber = partNumber,
            Description = dto.Description.Trim(),
            Quantity = dto.Quantity,
            Vin = dto.Vin.ToUpperInvariant(),
            RequestedBy = dto.RequestedBy.Trim(),
            InStock = onHand >= dto.Quantity,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        };
        db.PartsRequests.Add(entity);
        await db.SaveChangesAsync(ct);
        return PartsRequestDto.From(entity);
    }

    public async Task<PartsRequestDto?> ChangeStatusAsync(int id, RequestStatus next, CancellationToken ct)
    {
        var entity = await db.PartsRequests.FindAsync([id], ct);
        if (entity is null) return null;
        entity.TransitionTo(next, clock.GetUtcNow().UtcDateTime);

        if (next == RequestStatus.Fulfilled)
        {
            var stock = await db.Inventory.FindAsync([entity.PartNumber], ct);
            if (stock is not null) stock.OnHand = Math.Max(0, stock.OnHand - entity.Quantity);
        }

        await db.SaveChangesAsync(ct);
        return PartsRequestDto.From(entity);
    }
}
