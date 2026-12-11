using PartsRequest.Api.Domain;
using Xunit;

namespace PartsRequest.Api.Tests;

public class ApprovalWorkflowTests
{
    [Theory]
    [InlineData(RequestStatus.Pending, RequestStatus.Approved, true)]
    [InlineData(RequestStatus.Pending, RequestStatus.Rejected, true)]
    [InlineData(RequestStatus.Pending, RequestStatus.Fulfilled, false)]
    [InlineData(RequestStatus.Approved, RequestStatus.Fulfilled, true)]
    [InlineData(RequestStatus.Approved, RequestStatus.Rejected, false)]
    [InlineData(RequestStatus.Rejected, RequestStatus.Approved, false)]
    [InlineData(RequestStatus.Fulfilled, RequestStatus.Pending, false)]
    public void CanTransition_follows_the_approval_rules(RequestStatus from, RequestStatus to, bool expected)
        => Assert.Equal(expected, ApprovalWorkflow.CanTransition(from, to));
}
