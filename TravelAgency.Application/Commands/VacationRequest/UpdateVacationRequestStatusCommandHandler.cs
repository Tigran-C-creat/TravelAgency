using FluentValidation;
using MediatR;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Domain.Interfaces;
using TravelAgency.Shared.Constants;

namespace TravelAgency.Application.Commands.VacationRequest;

public sealed class UpdateVacationRequestStatusCommandHandler
    : IRequestHandler<UpdateVacationRequestStatusCommand>
{
    private readonly IRepository _repository;
    private readonly IRedisCacheService _cache;

    public UpdateVacationRequestStatusCommandHandler(
        IRepository repository,
        IRedisCacheService cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task Handle(
        UpdateVacationRequestStatusCommand request,
        CancellationToken cancellationToken)
    {
        UpdateVacationRequestStatusCommandValidator.Default.ValidateAndThrow(request);

        var vacationRequest =
            await _repository.GetOrThrowAsync<VacationRequestEntity>(
                request.VacationRequestId,
                cancellationToken);

        vacationRequest.Status = request.Status;

        await _repository.SaveChangesAsync(cancellationToken);
        
        await _cache.RemoveAsync(CacheKeys.AllVacationRequests);
    }
}

public sealed class UpdateVacationRequestStatusCommandValidator
    : AbstractValidator<UpdateVacationRequestStatusCommand>
{
    public static UpdateVacationRequestStatusCommandValidator Default { get; } = new();

    public UpdateVacationRequestStatusCommandValidator()
    {
        RuleFor(x => x.VacationRequestId)
            .NotEmpty()
            .WithMessage("Vacation request ID is required");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("The specified vacation request status does not exist");
    }
}