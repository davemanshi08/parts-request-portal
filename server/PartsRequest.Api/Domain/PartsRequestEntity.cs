namespace PartsRequest.Api.Domain;

public enum RequestStatus { Pending, Approved, Rejected, Fulfilled }

/// <summary>A workshop's request for a part against a specific vehicle.</summary>
public class PartsRequestEntity
{
    public int Id { get; set; }
    public required string PartNumber { get; set; }
    public required string Description { get; set; }
    public int Quantity { get; set; }
    public required string Vin { get; set; }
    public required string RequestedBy { get; set; }
    public RequestStatus Status { get; private set; } = RequestStatus.Pending;
    public bool InStock { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>Rowversion for optimistic concurrency, so two approvers can't overwrite each other.</summary>
    public byte[] RowVersion { get; set; } = [];

    public void TransitionTo(RequestStatus next, DateTime nowUtc)
    {
        if (!ApprovalWorkflow.CanTransition(Status, next))
            throw new InvalidStatusTransitionException(Status, next);
        Status = next;
        UpdatedAtUtc = nowUtc;
    }
}

public static class ApprovalWorkflow
{
    private static readonly Dictionary<RequestStatus, RequestStatus[]> Allowed = new()
    {
        [RequestStatus.Pending] = [RequestStatus.Approved, RequestStatus.Rejected],
        [RequestStatus.Approved] = [RequestStatus.Fulfilled],
        [RequestStatus.Rejected] = [],
        [RequestStatus.Fulfilled] = [],
    };

    public static bool CanTransition(RequestStatus from, RequestStatus to) => Allowed[from].Contains(to);
}

public sealed class InvalidStatusTransitionException(RequestStatus from, RequestStatus to)
    : Exception($"A {from} request cannot move to {to}.");
