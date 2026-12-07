using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Application.Commands.VacationRequest;
using TravelAgency.Application.DTOs.Response;
using TravelAgency.Application.Queries.GetVacationRequest;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Controllers;

/// <summary>
/// Контроллер для работы с заявками на отпуск.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class VacationRequestController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="mediator">медиатр</param>
    public VacationRequestController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Получает все заявки на отпуск.
    /// </summary>
    [Authorize(Roles = TravelAgencyRole.Employee)]
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VacationRequestDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var requests = await _mediator.Send(
            new GetVacationRequestsQuery(), cancellationToken);

        return Ok(requests);
    }

    /// <summary>
    /// Создает заявку на отпуск.
    /// </summary>  
    [Authorize(Roles = TravelAgencyRole.Client)]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]   
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVacationRequestAsync([FromBody] CreateVacationRequestCommand command, CancellationToken cancellationToken)
    {
        var vacationRequestId = await _mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, vacationRequestId); 
    }

    /// <summary>
    /// Обновляет статус заявки на отпуск.
    /// </summary>
    [Authorize(Roles = TravelAgencyRole.Employee)]
    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateVacationRequestStatusAsync(
        Guid id,
        [FromBody] VacationRequestStatus status,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateVacationRequestStatusCommand(id, status), cancellationToken);

        return NoContent();
    }
}