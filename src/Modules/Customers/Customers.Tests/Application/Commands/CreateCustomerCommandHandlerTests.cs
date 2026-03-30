using Customers.Application.Exceptions;
using Customers.Application.Commands;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;
using Customers.Tests.Builders;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Moq;
using Xunit;

namespace Customers.Tests.Application.Commands;

public class CreateCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly CreateCustomerCommandHandler _handler;

    public CreateCustomerCommandHandlerTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _handler = new CreateCustomerCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateCustomerAndReturnId_WhenValidCommandPassed()
    {
        // Arrange
        var command = new CreateCustomerCommand(
            "Jan",
            "Kowalski",
            ValidPeselGenerator.GetValidPesel(),
            "+48123456789",
            "Testowa 1",
            "Warszawa",
            "00-001",
            "jan.kowalski@example.com"
        );

        _repositoryMock.Setup(x => x.GetByPeselAsync(It.IsAny<Pesel>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        
        _repositoryMock.Verify(x => x.AddAsync(It.Is<Customer>(c => 
            c.FirstName == command.FirstName &&
            c.LastName == command.LastName &&
            c.Pesel.Value == command.Pesel &&
            c.Email.Value == command.Email
        ), It.IsAny<CancellationToken>()), Times.Once);
        
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowDuplicateValueException_WhenPeselAlreadyExists()
    {
        // Arrange
        var validPesel = ValidPeselGenerator.GetValidPesel();
        var command = new CreateCustomerCommand(
            "Jan",
            "Kowalski",
            validPesel,
            "+48123456789",
            "Testowa 1",
            "Warszawa",
            "00-001",
            "jan.kowalski@example.com"
        );

        var existingCustomer = CustomerBuilder.Given().WithPesel(validPesel).WithEmail("piotr.nowak@example.com").Build();

        _repositoryMock.Setup(x => x.GetByPeselAsync(It.IsAny<Pesel>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<CustomerDuplicatePeselException>()
                 .WithMessage("*Klient o podanym PESEL już istnieje w systemie.*");

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowDuplicateValueException_WhenEmailAlreadyExists()
    {
        // Arrange
        var command = new CreateCustomerCommand(
            "Jan",
            "Kowalski",
            ValidPeselGenerator.GetValidPesel(),
            "+48123456789",
            "Testowa 1",
            "Warszawa",
            "00-001",
            "jan.kowalski@example.com"
        );

        var existingCustomer = CustomerBuilder.Given()
            .WithPesel(ValidPeselGenerator.GenerateValidPesel("9001010012"))
            .WithEmail("jan.kowalski@example.com")
            .Build();

        _repositoryMock.Setup(x => x.GetByPeselAsync(It.IsAny<Pesel>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<CustomerDuplicateEmailException>()
                 .WithMessage("Klient o podanym adresie e-mail już istnieje w systemie.");

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCheckPeselAndEmailUniqueness_WhenCreatingCustomer()
    {
        // Arrange
        var command = new CreateCustomerCommand(
            "Jan",
            "Kowalski",
            ValidPeselGenerator.GetValidPesel(),
            "+48123456789",
            "Testowa 1",
            "Warszawa",
            "00-001",
            "jan.kowalski@example.com"
        );

        _repositoryMock.Setup(x => x.GetByPeselAsync(It.IsAny<Pesel>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByPeselAsync(
            It.Is<Pesel>(p => p.Value == command.Pesel), 
            It.IsAny<CancellationToken>()), Times.Once);
        
        _repositoryMock.Verify(x => x.GetByEmailAsync(
            It.Is<Email>(e => e.Value == command.Email), 
            It.IsAny<CancellationToken>()), Times.Once);
    }
}