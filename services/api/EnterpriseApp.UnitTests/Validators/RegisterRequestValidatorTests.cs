using FluentValidation.TestHelper;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.WebAPI.Validators;

namespace EnterpriseApp.UnitTests.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator = new();

    private static RegisterRequest Valid() => new(
        Email:       "user@example.com",
        Password:    "SecurePass@1",
        FirstName:   "John",
        LastName:    "Doe",
        InviteToken: "abc123token"
    );

    // â”€â”€ Valid case â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Valid_request_should_pass()
    {
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();
    }

    // â”€â”€ Password complexity rules â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Password_missing_uppercase_should_fail()
    {
        var req = Valid() with { Password = "nouppercase@1" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_missing_lowercase_should_fail()
    {
        var req = Valid() with { Password = "NOLOWERCASE@1" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_missing_digit_should_fail()
    {
        var req = Valid() with { Password = "NoDigitsHere@" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_missing_special_char_should_fail()
    {
        var req = Valid() with { Password = "NoSpecialChar1" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Password_shorter_than_8_should_fail()
    {
        var req = Valid() with { Password = "Ab1@" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Password);
    }

    // â”€â”€ Name rules â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Empty_first_name_should_fail()
    {
        var req = Valid() with { FirstName = "" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void Empty_last_name_should_fail()
    {
        var req = Valid() with { LastName = "" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.LastName);
    }

    // â”€â”€ Invite token rules â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public void Empty_invite_token_should_fail()
    {
        var req = Valid() with { InviteToken = "" };
        _validator.TestValidate(req).ShouldHaveValidationErrorFor(x => x.InviteToken);
    }
}
