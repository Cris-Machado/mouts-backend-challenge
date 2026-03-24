using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.WebApi.Features.Users;

/// <summary>
/// Tests for CreateUserRequestValidator to ensure request validation rules are correctly applied.
/// </summary>
public class CreateUserRequestValidatorTests
{
    private readonly CreateUserRequestValidator _validator = new();

    [Fact]
    public void ShouldAcceptValidRequest()
    {
        var request = BuildValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("")]
    public void ShouldRejectInvalidEmail(string email)
    {
        var request = BuildValidRequest();
        request.Email = email;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("")]
    public void ShouldRejectInvalidUsername(string username)
    {
        var request = BuildValidRequest();
        request.Username = username;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Theory]
    [InlineData("weak")]
    [InlineData("")]
    public void ShouldRejectInvalidPassword(string password)
    {
        var request = BuildValidRequest();
        request.Password = password;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData("invalid-phone")]
    [InlineData("0")]
    public void ShouldRejectInvalidPhone(string phone)
    {
        var request = BuildValidRequest();
        request.Phone = phone;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Phone);
    }

    [Fact]
    public void ShouldRejectUnknownStatus()
    {
        var request = BuildValidRequest();
        request.Status = UserStatus.Unknown;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void ShouldRejectNoneRole()
    {
        var request = BuildValidRequest();
        request.Role = UserRole.None;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Role);
    }

    private static CreateUserRequest BuildValidRequest() => new()
    {
        Email = "user@example.com",
        Username = "ValidUsername",
        Password = "ValidPassword123!",
        Phone = "+5511987654321",
        Status = UserStatus.Active,
        Role = UserRole.Admin
    };
}
