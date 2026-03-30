using Common.Domain.Exceptions;
using Materials.Application.Commands;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.InternalShared.Commands;
using Materials.Tests.Builders;
using FluentAssertions;
using Moq;
using Xunit;

namespace Materials.Tests.Application.Commands;

public class DeactivateMaterialCommandHandlerTests
{
    private readonly Mock<IMaterialRepository> _repositoryMock;
    private readonly DeactivateMaterialCommandHandler _handler;

    public DeactivateMaterialCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMaterialRepository>();
        _handler = new DeactivateMaterialCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCallDeleteByIdAsync_WhenMaterialExists()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(materialId).Build();
        var command = new DeactivateMaterialCommand(materialId);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(material);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.DeleteByIdAsync(materialId, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenMaterialNotFound()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var command = new DeactivateMaterialCommand(materialId);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<EntityNotFoundException<Material>>()
                 .WithMessage($"*{materialId}*");

        _repositoryMock.Verify(x => x.DeleteByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
