using System.Net;
using AutoMapper;
using FluentAssertions;
using Moq;
using TravelAgency.Application.Commands.Company;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Interfaces;
using TravelAgency.Shared.Exeptions;

namespace TravelAgency.Tests.Handlers.CommonHandlers;

public class CreateCompanyCommandHandlerTests
{
    private readonly Mock<IRepository> _repositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();

    private CreateCompanyCommandHandler Handler =>
        new(_repositoryMock.Object, _mapperMock.Object);

    /// <summary>
    /// Проверяет создание компании с корректным российским ИНН и возврат её ID.
    /// </summary>
    [Theory]
    [InlineData("7707083893")]
    [InlineData("500100732259")]
    public async Task Handle_WithValidCommand_ShouldCreateCompanyAndReturnId(string inn)
    {
        // Arrange
        var command = CreateCommand(inn: inn);
        var companyId = Guid.NewGuid();
        CompanyEntity? savedCompany = null;

        _repositoryMock
            .Setup(r => r.CompanyInnExistsAsync(inn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<CompanyEntity>(), It.IsAny<CancellationToken>()))
            .Callback<CompanyEntity, CancellationToken>((company, _) => savedCompany = company)
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _mapperMock
            .Setup(m => m.Map<CompanyEntity>(command))
            .Returns(new CompanyEntity
            {
                Id = companyId,
                Name = command.Name,
                Inn = command.Inn,
                LegalAddress = command.LegalAddress
            });

        // Act
        var result = await Handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(companyId);
        savedCompany.Should().NotBeNull();
        savedCompany!.Name.Should().Be(command.Name);
        savedCompany.Inn.Should().Be(command.Inn);
        savedCompany.LegalAddress.Should().Be(command.LegalAddress);

        _repositoryMock.Verify(
            r => r.CompanyInnExistsAsync(inn, It.IsAny<CancellationToken>()),
            Times.Once);
        _repositoryMock.Verify(
            r => r.AddAsync(savedCompany, It.IsAny<CancellationToken>()),
            Times.Once);
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        _mapperMock.Verify(m => m.Map<CompanyEntity>(command), Times.Once);
    }

    /// <summary>
    /// Проверяет, что существующий ИНН приводит к конфликту и компания не сохраняется.
    /// </summary>
    [Fact]
    public async Task Handle_WhenInnAlreadyExists_ShouldThrowConflictAndNotSaveCompany()
    {
        // Arrange
        var command = CreateCommand();
        _repositoryMock
            .Setup(r => r.CompanyInnExistsAsync(command.Inn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        var exception = await act.Should().ThrowAsync<LogicException>();
        exception.Which.StatusCode.Should().Be(HttpStatusCode.Conflict);
        exception.Which.Message.Should().Be("A company with this INN already exists.");

        _mapperMock.Verify(m => m.Map<CompanyEntity>(It.IsAny<CreateCompanyCommand>()), Times.Never);
        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<CompanyEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет отклонение ИНН неправильной длины или с неверной контрольной цифрой.
    /// </summary>
    [Theory]
    [InlineData("770708389")]
    [InlineData("7707083894")]
    [InlineData("500100732258")]
    [InlineData("770708389A")]
    public async Task Handle_WithInvalidInn_ShouldThrowValidationException(string inn)
    {
        // Arrange
        var command = CreateCommand(inn: inn);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("*INN must be a valid Russian 10- or 12-digit taxpayer number*");

        _repositoryMock.Verify(
            r => r.CompanyInnExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<CompanyEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет отдельное сообщение валидации для пустого ИНН.
    /// </summary>
    [Fact]
    public async Task Handle_WithEmptyInn_ShouldThrowValidationException()
    {
        // Arrange
        var command = CreateCommand(inn: string.Empty);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("*INN is required*");

        _repositoryMock.Verify(
            r => r.CompanyInnExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет, что название и юридический адрес обязательны.
    /// </summary>
    [Theory]
    [InlineData("", "Legal address", "Company name is required")]
    [InlineData("Company", "", "Legal address is required")]
    public async Task Handle_WithMissingRequiredData_ShouldThrowValidationException(
        string name,
        string legalAddress,
        string expectedMessage)
    {
        // Arrange
        var command = CreateCommand(name: name, legalAddress: legalAddress);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage($"*{expectedMessage}*");

        _repositoryMock.Verify(
            r => r.CompanyInnExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<CompanyEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет передачу токена отмены во все вызовы репозитория.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldPassCancellationToken_ToRepository()
    {
        // Arrange
        var command = CreateCommand();
        using var cts = new CancellationTokenSource();
        var cancellationToken = cts.Token;
        var company = new CompanyEntity { Id = Guid.NewGuid() };

        _repositoryMock
            .Setup(r => r.CompanyInnExistsAsync(command.Inn, cancellationToken))
            .ReturnsAsync(false);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<CompanyEntity>(), cancellationToken))
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(r => r.SaveChangesAsync(cancellationToken))
            .Returns(Task.CompletedTask);
        _mapperMock
            .Setup(m => m.Map<CompanyEntity>(command))
            .Returns(company);

        // Act
        await Handler.Handle(command, cancellationToken);

        // Assert
        _repositoryMock.Verify(r => r.CompanyInnExistsAsync(command.Inn, cancellationToken), Times.Once);
        _repositoryMock.Verify(r => r.AddAsync(company, cancellationToken), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(cancellationToken), Times.Once);
    }

    private static CreateCompanyCommand CreateCommand(
        string name = "Example Company",
        string inn = "7707083893",
        string legalAddress = "Moscow") =>
        new(name, inn, legalAddress);
}
