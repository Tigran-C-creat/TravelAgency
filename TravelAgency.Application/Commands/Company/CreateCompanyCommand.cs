using MediatR;

namespace TravelAgency.Application.Commands.Company;

/// <summary>
/// Команда для создания компании.
/// </summary>
public record CreateCompanyCommand(
    string Name,
    string Inn,
    string LegalAddress
) : IRequest<Guid>;