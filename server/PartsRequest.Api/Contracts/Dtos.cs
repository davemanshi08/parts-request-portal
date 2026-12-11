using System.ComponentModel.DataAnnotations;
using PartsRequest.Api.Domain;

namespace PartsRequest.Api.Contracts;

public sealed record CreatePartsRequestDto(
    [Required, MaxLength(40)] string PartNumber,
    [Required, MaxLength(200)] string Description,
    [Range(1, 999)] int Quantity,
    [Required, RegularExpression("^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$", ErrorMessage = "VIN must be 17 characters without I, O or Q.")] string Vin,
    [Required, MaxLength(80)] string RequestedBy);

public sealed record ChangeStatusDto([Required] RequestStatus Status);

public sealed record PartsRequestDto(
    int Id, string PartNumber, string Description, int Quantity, string Vin, string RequestedBy,
    string Status, bool InStock, DateTime CreatedAtUtc, DateTime UpdatedAtUtc)
{
    public static PartsRequestDto From(PartsRequestEntity e) => new(
        e.Id, e.PartNumber, e.Description, e.Quantity, e.Vin, e.RequestedBy,
        e.Status.ToString(), e.InStock, e.CreatedAtUtc, e.UpdatedAtUtc);
}
