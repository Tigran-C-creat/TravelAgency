using FluentAssertions;
using Moq;
using TravelAgency.Application.Commands.VacationRequest;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Domain.Interfaces;
using TravelAgency.Shared.Constants;
using TravelAgency.Shared.Exeptions;

namespace TravelAgency.Tests.Handlers.CommonHandlers;

public class UpdateVacationRequestStatusCommandHandlerTests
{
    private readonly Mock<IRedisCacheService> _cacheMock = new();
    private readonly Mock<IRepository> _repositoryMock = new();

    private UpdateVacationRequestStatusCommandHandler Handler =>
        new(_repositoryMock.Object, _cacheMock.Object);

    /// <summary>
    /// Проверяет обновление статуса заявки, сохранение изменений и очистку общего кеша заявок.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldUpdateStatus_SaveChangesAndClearCache()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var vacationRequest = new VacationRequestEntity
        {
            Id = requestId,
            Status = VacationRequestStatus.New
        };
        var command = new UpdateVacationRequestStatusCommand(
            requestId,
            VacationRequestStatus.Approved);

        _repositoryMock
            .Setup(r => r.GetOrThrowAsync<VacationRequestEntity>(
                requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vacationRequest);
        _repositoryMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _cacheMock
            .Setup(c => c.RemoveAsync(CacheKeys.AllVacationRequests))
            .Returns(Task.CompletedTask);

        // Act
        await Handler.Handle(command, CancellationToken.None);

        // Assert
        vacationRequest.Status.Should().Be(VacationRequestStatus.Approved);

        _repositoryMock.Verify(
            r => r.GetOrThrowAsync<VacationRequestEntity>(
                requestId, It.IsAny<CancellationToken>()),
            Times.Once);
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        _cacheMock.Verify(
            c => c.RemoveAsync(CacheKeys.AllVacationRequests),
            Times.Once);
    }

    /// <summary>
    /// Проверяет, что при отсутствии заявки исключение передаётся вызывающему коду,
    /// а сохранение и очистка кеша не выполняются.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldPropagateNotFoundException_WhenRequestDoesNotExist()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var command = new UpdateVacationRequestStatusCommand(
            requestId,
            VacationRequestStatus.Approved);

        _repositoryMock
            .Setup(r => r.GetOrThrowAsync<VacationRequestEntity>(
                requestId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException());

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
        _cacheMock.Verify(
            c => c.RemoveAsync(It.IsAny<string>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет, что пустой ID отклоняется валидацией до обращения к репозиторию.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenIdIsEmpty()
    {
        // Arrange
        var command = new UpdateVacationRequestStatusCommand(
            Guid.Empty,
            VacationRequestStatus.Approved);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("*Vacation request ID is required*");

        _repositoryMock.Verify(
            r => r.GetOrThrowAsync<VacationRequestEntity>(
                It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _cacheMock.Verify(
            c => c.RemoveAsync(It.IsAny<string>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет, что недопустимое значение статуса отклоняется до обращения к репозиторию.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenStatusIsInvalid()
    {
        // Arrange
        var command = new UpdateVacationRequestStatusCommand(
            Guid.NewGuid(),
            (VacationRequestStatus)99);

        // Act
        Func<Task> act = () => Handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("*The specified vacation request status does not exist*");

        _repositoryMock.Verify(
            r => r.GetOrThrowAsync<VacationRequestEntity>(
                It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _cacheMock.Verify(
            c => c.RemoveAsync(It.IsAny<string>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет передачу токена отмены в методы репозитория.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldPassCancellationToken_ToRepository()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var command = new UpdateVacationRequestStatusCommand(
            requestId,
            VacationRequestStatus.InProgress);
        using var cts = new CancellationTokenSource();
        var cancellationToken = cts.Token;
        var vacationRequest = new VacationRequestEntity
        {
            Id = requestId,
            Status = VacationRequestStatus.New
        };

        _repositoryMock
            .Setup(r => r.GetOrThrowAsync<VacationRequestEntity>(requestId, cancellationToken))
            .ReturnsAsync(vacationRequest);
        _repositoryMock
            .Setup(r => r.SaveChangesAsync(cancellationToken))
            .Returns(Task.CompletedTask);
        _cacheMock
            .Setup(c => c.RemoveAsync(CacheKeys.AllVacationRequests))
            .Returns(Task.CompletedTask);

        // Act
        await Handler.Handle(command, cancellationToken);

        // Assert
        _repositoryMock.Verify(
            r => r.GetOrThrowAsync<VacationRequestEntity>(requestId, cancellationToken),
            Times.Once);
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(cancellationToken),
            Times.Once);
    }
}
