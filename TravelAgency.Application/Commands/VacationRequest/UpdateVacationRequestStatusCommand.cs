using MediatR;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Commands.VacationRequest;

/// <summary>
/// Команда обновления статуса заявки на отпуск.
/// </summary>
public record UpdateVacationRequestStatusCommand(
    Guid VacationRequestId,
    VacationRequestStatus Status) : IRequest;
