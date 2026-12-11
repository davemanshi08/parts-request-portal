using Microsoft.AspNetCore.Mvc;
using PartsRequest.Api.Contracts;
using PartsRequest.Api.Domain;
using PartsRequest.Api.Services;

namespace PartsRequest.Api.Controllers;

[ApiController]
[Route("api/parts-requests")]
public sealed class PartsRequestsController(IPartsRequestService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<PartsRequestDto>> List([FromQuery] RequestStatus? status, CancellationToken ct)
        => service.ListAsync(status, ct);

    [HttpPost]
    [ProducesResponseType<PartsRequestDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<PartsRequestDto>> Create(CreatePartsRequestDto dto, CancellationToken ct)
    {
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(List), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<PartsRequestDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PartsRequestDto>> ChangeStatus(int id, ChangeStatusDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await service.ChangeStatusAsync(id, dto.Status, ct);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidStatusTransitionException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
