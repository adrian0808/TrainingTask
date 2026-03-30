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

public class GetAllMaterialsQueryHandlerTests
{
    private readonly Mock<IMaterialRepository> _repositoryMock;
    private readonly GetAllMaterialsQueryHandler _handler;

    public GetAllMaterialsQueryHandlerTests()
    {
        _repositoryMock = new Mock<IMaterialRepository>();
        _handler = new GetAllMaterialsQueryHandler(_repositoryMock.Object);

        new MaterialMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnAllMaterials_WhenActiveOnlyIsFalse()
    {
        // Arrange
        var material1 = MaterialBuilder.Given().WithName("Miedź").WithIsActive(true).Build();
        var material2 = MaterialBuilder.Given().WithName("Aluminium").WithIsActive(false).Build();
        var materials = new List<Material> { material1, material2 };
        var query = new GetAllMaterialsQuery(ActiveOnly: false);

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(materials);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Select(m => m.Name).Should().Contain("Miedź");
        result.Select(m => m.Name).Should().Contain("Aluminium");
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyActiveMaterials_WhenActiveOnlyIsTrue()
    {
        // Arrange
        var material1 = MaterialBuilder.Given().WithName("Miedź").WithIsActive(true).Build();
        var material2 = MaterialBuilder.Given().WithName("Aluminium").WithIsActive(false).Build();
        var materials = new List<Material> { material1, material2 };
        var query = new GetAllMaterialsQuery(ActiveOnly: true);

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(materials);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Miedź");
        result.First().IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoMaterialsExist()
    {
        // Arrange
        var query = new GetAllMaterialsQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new List<Material>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryGetAllAsync_WhenHandlingQuery()
    {
        // Arrange
        var query = new GetAllMaterialsQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new List<Material>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
