using Materials.Application.Mapping;
using Materials.Application.Queries;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.InternalShared.Queries;
using Materials.Shared.Dtos;
using Materials.Tests.Builders;
using FluentAssertions;
using Mapster;
using Moq;
using Xunit;

namespace Materials.Tests.Application.Queries;

public class GetMaterialByIdQueryHandlerTests
{
    private readonly Mock<IMaterialRepository> _repositoryMock;
    private readonly GetMaterialByIdQueryHandler _handler;

    public GetMaterialByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IMaterialRepository>();
        _handler = new GetMaterialByIdQueryHandler(_repositoryMock.Object);

        new MaterialMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnMaterialDto_WhenMaterialExists()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(materialId).Build();
        var query = new GetMaterialByIdQuery(materialId);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(material);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(materialId);
        result.Name.Should().Be("Miedź");
        result.Code.Should().Be("CU-001");
        result.Unit.Should().Be("Kg");
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenMaterialNotFound()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var query = new GetMaterialByIdQuery(materialId);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryWithCorrectId_WhenHandlingQuery()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var query = new GetMaterialByIdQuery(materialId);

        _repositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Material?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
