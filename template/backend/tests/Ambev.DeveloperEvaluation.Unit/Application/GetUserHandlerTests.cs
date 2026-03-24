using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly GetUserHandler _handler;
    private readonly Fixture _fixture;

    public GetUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserHandler(_userRepository, _mapper);
        _fixture = new Fixture();

        _fixture.Customize<User>(c => c
            .FromFactory(() => new User
            {
                Id = Guid.NewGuid(),
                Username = "test-user",
                Email = "test@example.com",
                Phone = "+5511999999999",
                Password = "Test@123456",
                Status = UserStatus.Active,
                Role = UserRole.Customer
            })
            .OmitAutoProperties());

        _fixture.Customize<GetUserResult>(c => c
            .With(x => x.Id, Guid.NewGuid())
            .With(x => x.Name, "test-user")
            .With(x => x.Email, "test@example.com")
            .With(x => x.Phone, "+5511999999999")
            .With(x => x.Status, UserStatus.Active)
            .With(x => x.Role, UserRole.Customer));
    }

    [Fact(DisplayName = "Given existing user When handling GetUser Then returns mapped result")]
    public async Task Handle_ExistingUser_ReturnsMappedResult()
    {
        var userId = _fixture.Create<Guid>();
        var command = new GetUserCommand(userId);
        var user = _fixture.Create<User>();
        user.Id = userId;
        var expected = _fixture.Create<GetUserResult>();

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns(user);
        _mapper.Map<GetUserResult>(user).Returns(expected);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
        await _userRepository.Received(1).GetByIdAsync(userId, Arg.Any<CancellationToken>());
        _mapper.Received(1).Map<GetUserResult>(user);
    }

    [Fact(DisplayName = "Given non-existing user When handling GetUser Then throws not found")]
    public async Task Handle_NonExistingUser_ThrowsKeyNotFoundException()
    {
        var userId = _fixture.Create<Guid>();
        var command = new GetUserCommand(userId);

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns((User?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"User with ID {userId} not found");
    }

    [Fact(DisplayName = "Given invalid command When handling GetUser Then throws validation exception")]
    public async Task Handle_InvalidCommand_ThrowsValidationException()
    {
        var command = new GetUserCommand(Guid.Empty);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
        await _userRepository.DidNotReceive().GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }
}
