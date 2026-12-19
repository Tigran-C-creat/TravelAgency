using TravelAgency.Domain.Interfaces;
using FluentValidation;
using MediatR;
using AutoMapper;
using TravelAgency.Domain.Entities;
using TravelAgency.Shared.Exeptions;
using System.Net;

namespace TravelAgency.Application.Commands.Company;

public sealed class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Guid>
{
    private readonly IRepository _repository;

    private readonly IMapper _mapper;


    public CreateCompanyCommandHandler(IRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        CreateCompanyCommandValidator.Default.ValidateAndThrow(request);

        if (await _repository.CompanyInnExistsAsync(request.Inn, cancellationToken))
        {
            throw new LogicException("A company with this INN already exists.")
            {
                StatusCode = HttpStatusCode.Conflict
            };
        }

        var entity = _mapper.Map<CompanyEntity>(request);


        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

public sealed class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public static CreateCompanyCommandValidator Default { get; } = new();

    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Company name is required");

        RuleFor(x => x.Inn)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("INN is required")
            .Must(IsValidRussianInn)
            .WithMessage("INN must be a valid Russian 10- or 12-digit taxpayer number");

        RuleFor(x => x.LegalAddress)
            .NotEmpty()
            .WithMessage("Legal address is required");
    }

    private static bool IsValidRussianInn(string? inn)
    {
        if (inn is null || (inn.Length != 10 && inn.Length != 12) ||
            inn.Any(character => character < '0' || character > '9'))
        {
            return false;
        }

        if (inn.Length == 10)
        {
            int[] weights = { 2, 4, 10, 3, 5, 9, 4, 6, 8 };
            return CalculateCheckDigit(inn, weights) == inn[9] - '0';
        }

        int[] eleventhDigitWeights = { 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };
        int[] twelfthDigitWeights = { 3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };

        return CalculateCheckDigit(inn, eleventhDigitWeights) == inn[10] - '0' &&
               CalculateCheckDigit(inn, twelfthDigitWeights) == inn[11] - '0';
    }

    private static int CalculateCheckDigit(string inn, int[] weights)
    {
        var weightedSum = 0;
        for (var index = 0; index < weights.Length; index++)
        {
            weightedSum += (inn[index] - '0') * weights[index];
        }

        return weightedSum % 11 % 10;
    }
}
