using Materials.Application.Commands;
using Materials.Application.Exceptions;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.Domain.ValueObjects;
using Materials.InternalShared.Commands;
using Materials.Tests.Builders;
using FluentAssertions;
using Moq;
using Xunit;

namespace Materials.Tests.Application.Commands;

public class CreateMaterialCommandHandlerTests
{
    private readonly Mock<IMaterialRepository> _repositoryMock;
    private readonly CreateMaterialCommandHandler _handler;

    public CreateMaterialCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMaterialRepository>();
        _handler = new CreateMaterialCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateMaterialAndReturnId_WhenValidCommandPassed()
    {
        // Arrange
        var command = new CreateMaterialCommand("Miedź", "CU-001", "Kg");

        _repositoryMock.Setup(x => x.GetByCodeAsync(It.IsAny<MaterialCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();

        _repositoryMock.Verify(x => x.AddAsync(It.Is<Material>(m =>
            m.Name == command.Name &&
            m.Code.Value == command.Code &&
            m.Unit.ToString() == command.Unit
        ), It.IsAny<CancellationToken>()), Times.Once);

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowMaterialDuplicateCodeException_WhenCodeAlreadyExists()
    {
        // Arrange
        var command = new CreateMaterialCommand("Miedź", "CU-001", "Kg");
        var existingMaterial = MaterialBuilder.Given().WithCode("CU-001").Build();

        _repositoryMock.Setup(x => x.GetByCodeAsync(It.IsAny<MaterialCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingMaterial);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<MaterialDuplicateCodeException>()
                 .WithMessage("*Surowiec o podanym kodzie już istnieje w systemie*");

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Material>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCheckCodeUniqueness_WhenCreatingMaterial()
    {
        // Arrange
        var command = new CreateMaterialCommand("Miedź", "CU-001", "Kg");

        _repositoryMock.Setup(x => x.GetByCodeAsync(It.IsAny<MaterialCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByCodeAsync(
            It.Is<MaterialCode>(c => c.Value == command.Code),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("")]
    public async Task Handle_ShouldThrowInvalidFormatException_WhenInvalidUnitPassed(string invalidUnit)
    {
        // Arrange
        var command = new CreateMaterialCommand("Miedź", "CU-001", invalidUnit);

        _repositoryMock.Setup(x => x.GetByCodeAsync(It.IsAny<MaterialCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<Common.Domain.Exceptions.InvalidFormatException>()
                 .WithMessage("*Nieprawidłowa jednostka miary*");
    }
}
