using Common.Domain.Exceptions;
using Materials.Domain;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.ValueObjects;
using Materials.InternalShared.Events;
using Materials.Tests.Builders;
using FluentAssertions;
using Xunit;

namespace Materials.Tests.Domain.Models;

public class MaterialTests
{
    [Fact]
    public void Ctor_ShouldCreateMaterial_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(id).Build();

        // Assert
        material.Id.Should().Be(id);
        material.Name.Should().Be("Miedź");
        material.Code.Value.Should().Be("CU-001");
        material.Unit.Should().Be(UnitOfMeasure.Kg);
        material.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Ctor_ShouldTrimName_WhenWhitespacePassed()
    {
        // Arrange & Act
        var material = MaterialBuilder.Given()
            .WithName("  Miedź  ")
            .Build();

        // Assert
        material.Name.Should().Be("Miedź");
    }

    [Fact]
    public void Ctor_ShouldPublishMaterialCreated_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var material = MaterialBuilder.Given().WithId(id).Build();

        // Assert
        material.Events.Should().HaveCount(1);
        material.Events.First().Should().BeOfType<MaterialCreatedEvent>();
        var createdEvent = (MaterialCreatedEvent)material.Events.First();
        createdEvent.MaterialId.Should().Be(id);
        createdEvent.Name.Should().Be("Miedź");
        createdEvent.Code.Should().Be("CU-001");
        createdEvent.Unit.Should().Be("Kg");
        createdEvent.IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Ctor_ShouldThrowEmptyValueException_WhenNameIsEmpty(string? invalidName)
    {
        // Act
        Action act = () => _ = new Material(
            Guid.NewGuid(),
            invalidName!,
            new MaterialCode("CU-001"),
            UnitOfMeasure.Kg
        );

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("*Nazwa surowca nie może być pusta*")
           .And.ParameterName.Should().Be("name");
    }

    [Fact]
    public void Update_ShouldUpdateNameUnitAndIsActive_WhenValidInputPassed()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();

        // Act
        material.Update("Aluminium", UnitOfMeasure.Ton, false);

        // Assert
        material.Name.Should().Be("Aluminium");
        material.Unit.Should().Be(UnitOfMeasure.Ton);
        material.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Update_ShouldTrimName_WhenWhitespacePassed()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();

        // Act
        material.Update("  Aluminium  ", UnitOfMeasure.Ton, true);

        // Assert
        material.Name.Should().Be("Aluminium");
    }

    [Fact]
    public void Update_ShouldPublishMaterialUpdated_WhenValidInputPassed()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();
        material.ClearEvents();

        // Act
        material.Update("Aluminium", UnitOfMeasure.Ton, false);

        // Assert
        material.Events.Should().HaveCount(1);
        var updatedEvent = (MaterialUpdatedEvent)material.Events.First();
        updatedEvent.MaterialId.Should().Be(material.Id);
        updatedEvent.Name.Should().Be("Aluminium");
        updatedEvent.Unit.Should().Be("Ton");
        updatedEvent.IsActive.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Update_ShouldThrowEmptyValueException_WhenNameIsEmpty(string? invalidName)
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();

        // Act
        Action act = () => material.Update(invalidName!, UnitOfMeasure.Kg, true);

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("*Nazwa surowca nie może być pusta*");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse_WhenCalled()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();

        // Act
        material.Deactivate();

        // Assert
        material.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_ShouldPublishMaterialDeactivated_WhenCalled()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();
        material.ClearEvents();

        // Act
        material.Deactivate();

        // Assert
        material.Events.Should().HaveCount(1);
        var deactivatedEvent = (MaterialDeactivatedEvent)material.Events.First();
        deactivatedEvent.MaterialId.Should().Be(material.Id);
        deactivatedEvent.Code.Should().Be("CU-001");
    }

    [Fact]
    public void ClearEvents_ShouldRemoveAllEvents_WhenCalled()
    {
        // Arrange
        var material = MaterialBuilder.Given().Build();

        // Act
        material.ClearEvents();

        // Assert
        material.Events.Should().BeEmpty();
    }
}
