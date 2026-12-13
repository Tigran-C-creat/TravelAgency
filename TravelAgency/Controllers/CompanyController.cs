using TravelAgency.Application.Commands.Company;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Controllers
{
    /// <summary>
    /// Контроллер для работы с компаниями.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="mediator">медиатр</param>
        public CompanyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Добавление Компании;   
        /// </summary>
        /// <param name="command">Команда на добавление компании</param>
        /// <returns>Идентификатор созданной компании</returns>
        [Authorize(Roles = TravelAgencyRole.Employee)]
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateCompanyAsync([FromBody] CreateCompanyCommand command, CancellationToken cancellationToken)
        {
            var companyId = await _mediator.Send(command, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, companyId);
        }
    }
}
