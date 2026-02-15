using FluentAssertions;
using Moq;
using TrueCode.UserService.Application.Abstractions;
using TrueCode.UserService.Application.Commands;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Repositories;
using Xunit;

namespace TrueCode.UserService.UnitTests;


public class LoginUserCommandTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IJwtProvider> _jwtProviderMock;
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _jwtProviderMock = new Mock<IJwtProvider>();
        _handler = new LoginUserCommandHandler(
            _repositoryMock.Object,
            _jwtProviderMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ShouldReturnSuccessWithToken()
    {
        // Arrange
        var command = new LoginUserCommand("john_doe", "Test123");
        var user = new User()
        {
            Name = "john_doe",
            Password = "Test123"
        };
        var expectedToken = "jwt_token_123";

        _repositoryMock
            .Setup(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _jwtProviderMock
            .Setup(x => x.Generate(user))
            .Returns(expectedToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(expectedToken);
        
        _repositoryMock.Verify(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()), Times.Once);
        _jwtProviderMock.Verify(x => x.Generate(user), Times.Once);
    }

    [Fact]
    public async Task Handle_UserNotFound_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand("Неправильный коля", "Test123");

        _repositoryMock
            .Setup(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials");
        
        _jwtProviderMock.Verify(x => x.Generate(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand("Петр пупкин", "WrongPassword");
        var user = new User()
        {
            Name = "Петр пупкин",
            Password = "truePassword"
        };
        _repositoryMock
            .Setup(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials");
        
        _jwtProviderMock.Verify(x => x.Generate(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        var command = new LoginUserCommand("john_doe", "Test123");

        _repositoryMock
            .Setup(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database connection failed"));

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Database connection failed");
    }

    [Fact]
    public async Task Handle_JwtProviderThrowsException_ShouldPropagateException()
    {
        // Arrange
        var command = new LoginUserCommand("john_doe", "Test123");
        var user = new User()
        {
            Name = "john_doe",
            Password = "Test123"
        };

        _repositoryMock
            .Setup(x => x.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _jwtProviderMock
            .Setup(x => x.Generate(user))
            .Throws(new Exception("JWT generation failed"));

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("JWT generation failed");
    }
}