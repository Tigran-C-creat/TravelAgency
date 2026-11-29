using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TravelAgency.Application.Commands.Client;
using TravelAgency.Application.DTOs.Response;
using TravelAgency.Application.Queries.GetClient;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Controllers
{
    /// <summary>
    /// Контроллер для работы с клиентами.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="mediator">медиатр</param>
        public ClientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Получает клиента по идентификатору, в т.ч. списка его Отпусков.
        /// </summary>
        /// <param name="id">Идентификатор клиента</param>
        /// <returns>Данные клиента</returns>
        [Authorize(Roles = TravelAgencyRole.Employee)]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClientDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetClientWithVacationsAsync(Guid id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetClientByIdQuery(id), cancellationToken));
        }

        /// <summary>
        /// Cоздает клиента
        /// </summary>
        [Authorize(Roles = TravelAgencyRole.Employee)]
        [HttpPost]
        [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> CreateClient([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
        {
            var clientid = await _mediator.Send(command, cancellationToken);
            return StatusCode(201, clientid); 
        }

        /// <summary>
        /// Обновляет данные клиента
        /// </summary>
        [Authorize(Roles = TravelAgencyRole.Employee)]
        [HttpPatch]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateClient([FromBody] UpdateClientCommand command, CancellationToken cancellationToken)
        {
            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
