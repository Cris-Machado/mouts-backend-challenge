using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="CreateUserHandler"/> class.
/// </summary>
public class CreateUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly CreateUserHandler _handler;
    private readonly Fixture _fixture;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateUserHandlerTests"/> class.
    /// Sets up the test dependencies and creates fake data generators.
    /// </summary>
    public CreateUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _handler = new CreateUserHandler(_userRepository, _mapper, _passwordHasher);
        _fixture = new Fixture();

        // Customize CreateUserCommand with valid data that passes validation
        _fixture.Customize<CreateUserCommand>(c => c
            .With(x => x.Username, "testuser")
            .With(x => x.Email, "test@example.com")
            .With(x => x.Password, "Test@123456")
            .With(x => x.Phone, "+5511999999999")
            .With(x => x.Status, UserStatus.Active)
            .With(x => x.Role, UserRole.Customer));

        // Customize User with valid data
        _fixture.Customize<User>(c => c
            .FromFactory(() => new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Email = "test@example.com",
                Password = "Test@123456",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Customer
            })
            .OmitAutoProperties());
    }

    /// <summary>
    /// Tests that a valid user creation request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid user data When creating user Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        var user = _fixture.Create<User>();
        var result = new CreateUserResult { Id = user.Id };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Should().NotBeNull();
        createUserResult.Id.Should().Be(user.Id);
        await _userRepository.Received(1).CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that an invalid user creation request throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid user data When creating user Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new CreateUserCommand(); // Empty command will fail validation

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that the password is hashed before saving the user.
    /// </summary>
    [Fact(DisplayName = "Given user creation request When handling Then password is hashed")]
    public async Task Handle_ValidRequest_HashesPassword()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        var originalPassword = command.Password;
        const string hashedPassword = "h@shedPassw0rd";
        var user = _fixture.Create<User>();

        _mapper.Map<User>(command).Returns(user);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(originalPassword).Returns(hashedPassword);

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _passwordHasher.Received(1).HashPassword(originalPassword);
        await _userRepository.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Password == hashedPassword),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that the mapper is called with the correct command.
    /// </summary>
    [Fact(DisplayName = "Given valid command When handling Then maps command to user entity")]
    public async Task Handle_ValidRequest_MapsCommandToUser()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        var user = _fixture.Create<User>();

        _mapper.Map<User>(command).Returns(user);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _mapper.Received(1).Map<User>(Arg.Is<CreateUserCommand>(c =>
            c.Username == command.Username &&
            c.Email == command.Email &&
            c.Phone == command.Phone &&
            c.Status == command.Status &&
            c.Role == command.Role));
    }

    [Fact(DisplayName = "Given user creation with Admin role When creating Then user created with Admin role")]
    public async Task Handle_CreateAdminUser_UserCreatedWithAdminRole()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        command.Role = UserRole.Admin;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Email = command.Email,
            Password = command.Password,
            Phone = command.Phone,
            Status = UserStatus.Active,
            Role = UserRole.Admin
        };

        var result = new CreateUserResult { Id = user.Id };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Should().NotBeNull();
        await _userRepository.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Role == UserRole.Admin),
            Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given user creation with Manager role When creating Then user created with Manager role")]
    public async Task Handle_CreateManagerUser_UserCreatedWithManagerRole()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        command.Role = UserRole.Manager;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Email = command.Email,
            Password = command.Password,
            Phone = command.Phone,
            Status = UserStatus.Active,
            Role = UserRole.Manager
        };

        var result = new CreateUserResult { Id = user.Id };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Should().NotBeNull();
        await _userRepository.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Role == UserRole.Manager),
            Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given user creation with Suspended status When creating Then user created with Suspended status")]
    public async Task Handle_CreateSuspendedUser_UserCreatedWithSuspendedStatus()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        command.Status = UserStatus.Suspended;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Email = command.Email,
            Password = command.Password,
            Phone = command.Phone,
            Status = UserStatus.Suspended,
            Role = command.Role
        };

        var result = new CreateUserResult { Id = user.Id };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Should().NotBeNull();
        await _userRepository.Received(1).CreateAsync(
            Arg.Is<User>(u => u.Status == UserStatus.Suspended),
            Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given user creation When handling Then user receives unique ID")]
    public async Task Handle_CreateUser_UserReceivesUniqueId()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = command.Username,
            Email = command.Email,
            Password = command.Password,
            Phone = command.Phone,
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        var result = new CreateUserResult { Id = userId };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Id.Should().Be(userId);
        createUserResult.Id.Should().NotBe(Guid.Empty);
    }

    [Fact(DisplayName = "Given user with 8+ character password When creating Then creates successfully")]
    public async Task Handle_ValidPasswordLength_CreatesSuccessfully()
    {
        // Given
        var command = _fixture.Create<CreateUserCommand>();
        command.Password = "ValidPassword@123";

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Email = command.Email,
            Password = "hashedPassword",
            Phone = command.Phone,
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        var result = new CreateUserResult { Id = user.Id };

        _mapper.Map<User>(command).Returns(user);
        _mapper.Map<CreateUserResult>(user).Returns(result);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.HashPassword(command.Password).Returns("hashedPassword");

        // When
        var createUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createUserResult.Should().NotBeNull();
        _passwordHasher.Received(1).HashPassword(command.Password);
    }

    [Fact(DisplayName = "Given multiple user creations When creating Then each user gets unique ID")]
    public async Task Handle_MultipleUserCreations_EachUserGetsUniqueId()
    {
        // Given
        var command1 = _fixture.Create<CreateUserCommand>();
        var command2 = _fixture.Create<CreateUserCommand>();

        var user1 = new User { Id = Guid.NewGuid(), Username = command1.Username, Email = command1.Email };
        var user2 = new User { Id = Guid.NewGuid(), Username = command2.Username, Email = command2.Email };

        var result1 = new CreateUserResult { Id = user1.Id };
        var result2 = new CreateUserResult { Id = user2.Id };

        _mapper.Map<User>(command1).Returns(user1);
        _mapper.Map<User>(command2).Returns(user2);
        _mapper.Map<CreateUserResult>(user1).Returns(result1);
        _mapper.Map<CreateUserResult>(user2).Returns(result2);
        _userRepository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(x => x.Arg<User>());
        _passwordHasher.HashPassword(Arg.Any<string>()).Returns("hashedPassword");

        // When
        var result1Created = await _handler.Handle(command1, CancellationToken.None);
        var result2Created = await _handler.Handle(command2, CancellationToken.None);

        // Then
        result1Created.Id.Should().NotBe(result2Created.Id);
        result1Created.Id.Should().Be(user1.Id);
        result2Created.Id.Should().Be(user2.Id);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsInvalidOperationException()
    {
        var command = _fixture.Create<CreateUserCommand>();
        var existingUser = new User { Id = Guid.NewGuid(), Email = command.Email };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(existingUser);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*{command.Email}*");
        await _userRepository.DidNotReceive().CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }
}
