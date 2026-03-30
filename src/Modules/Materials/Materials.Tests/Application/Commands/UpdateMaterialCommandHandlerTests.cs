using Common.Domain.Exceptions;
using Materials.Application.Commands;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.InternalShared.Commands;
using Materials.Tests.Builders;
using FluentAssertions;
using Moq;
using Xunit;

namespace Materials.Tests.Application.Commands;

public class UpdateMaterialCommandHandlerTests
{
    private readonly Mock<IMaterialRepository> _repositoryMock;
    private readonly UpdateMaterialCommandHandler _handler;

    public UpdateMaterialCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMaterialRepository>();
        _handler = new UpdateMaterialCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateMaterial_WhenValidCommandPassed()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(materialId).Build();
        var command = new UpdateMaterialCommand(materialId, "Aluminium", "Ton", false);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(material);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        material.Name.Should().Be("Aluminium");
        material.Unit.Should().Be(UnitOfMeasure.Ton);
        material.IsActive.Should().BeFalse();

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenMaterialNotFound()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var command = new UpdateMaterialCommand(materialId, "Aluminium", "Ton", false);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<EntityNotFoundException<Material>>()
                 .WithMessage($"*{materialId}*");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowInvalidFormatException_WhenInvalidUnitPassed()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(materialId).Build();
        var command = new UpdateMaterialCommand(materialId, "Aluminium", "invalid", true);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(material);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidFormatException>()
                 .WithMessage("*Nieprawidłowa jednostka miary*");
    }
}
