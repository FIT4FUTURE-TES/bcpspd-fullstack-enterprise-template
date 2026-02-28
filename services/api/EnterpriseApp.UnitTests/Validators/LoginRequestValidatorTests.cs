using FluentAssertions;
using FluentValidation.TestHelper;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.WebAPI.Validators;

namespace EnterpriseApp.UnitTests.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    // â”€â”€ Valid cases â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Valid_credentials_should_pass()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", "Password1"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    // â”€â”€ Email rules â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Empty_email_should_fail()
    {
        var result = _validator.TestValidate(new LoginRequest("", "Password1"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("notanemail")]
    [InlineData("missing@")]
    [InlineData("@nodomain.com")]
    public void Invalid_email_format_should_fail(string email)
    {
        var result = _validator.TestValidate(new LoginRequest(email, "Password1"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Email_exceeding_256_chars_should_fail()
    {
        var email = new string('a', 252) + "@x.com"; // 258 chars â€” over the 256 limit
        var result = _validator.TestValidate(new LoginRequest(email, "Password1"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    // â”€â”€ Password rules â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Empty_password_should_fail()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", ""));
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_shorter_than_8_chars_should_fail()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", "Pass1"));
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_exactly_8_chars_should_pass()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", "Password"));
        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }
}
