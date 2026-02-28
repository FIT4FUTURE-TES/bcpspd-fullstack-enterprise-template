using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using EnterpriseApp.Core.DTOs.Auth;
using EnterpriseApp.Infrastructure.Data;
using EnterpriseApp.Infrastructure.Services;

namespace EnterpriseApp.UnitTests.Services;

/// <summary>
/// Tests InviteService token generation, validation and consumption
/// using an EF Core InMemory database.
/// </summary>
public class InviteServiceTests : IDisposable
{
    private readonly ApplicationDbContext _db;
    private readonly InviteService _svc;

    public InviteServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // isolated per test
            .Options;

        _db  = new ApplicationDbContext(options);
        _svc = new InviteService(_db);
    }

    public void Dispose() => _db.Dispose();

    // â”€â”€ CreateInviteAsync â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public async Task CreateInvite_should_store_token_hash_not_raw_token()
    {
        var response = await _svc.CreateInviteAsync(
            new CreateInviteRequest("invited@example.com", "User"),
            createdById: Guid.NewGuid());

        var stored = await _db.InviteTokens.SingleAsync();

        stored.TokenHash.Should().NotBe(response.Token,
            "raw token must not be stored â€” only its SHA256 hash");
        stored.Email.Should().Be("invited@example.com");
        stored.Role.Should().Be("User");
    }

    [Fact]
    public async Task CreateInvite_should_set_expiry_48_hours_from_now()
    {
        await _svc.CreateInviteAsync(
            new CreateInviteRequest("invited@example.com", "User"),
            createdById: Guid.NewGuid());

        var stored = await _db.InviteTokens.SingleAsync();
        stored.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(48), TimeSpan.FromSeconds(5));
    }

    // â”€â”€ ValidateInviteAsync â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public async Task ValidateInvite_with_correct_token_and_email_should_return_invite()
    {
        var response = await _svc.CreateInviteAsync(
            new CreateInviteRequest("user@example.com", "User"),
            createdById: Guid.NewGuid());

        var invite = await _svc.ValidateInviteAsync(response.Token, "user@example.com");

        invite.Should().NotBeNull();
    }

    [Fact]
    public async Task ValidateInvite_with_wrong_email_should_return_null()
    {
        var response = await _svc.CreateInviteAsync(
            new CreateInviteRequest("correct@example.com", "User"),
            createdById: Guid.NewGuid());

        var invite = await _svc.ValidateInviteAsync(response.Token, "wrong@example.com");

        invite.Should().BeNull();
    }

    [Fact]
    public async Task ValidateInvite_with_invalid_token_should_return_null()
    {
        await _svc.CreateInviteAsync(
            new CreateInviteRequest("user@example.com", "User"),
            createdById: Guid.NewGuid());

        var invite = await _svc.ValidateInviteAsync("completelywrongtoken", "user@example.com");

        invite.Should().BeNull();
    }

    // â”€â”€ ConsumeInviteAsync â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [Fact]
    public async Task ConsumeInvite_should_mark_token_used()
    {
        var response = await _svc.CreateInviteAsync(
            new CreateInviteRequest("user@example.com", "User"),
            createdById: Guid.NewGuid());

        var invite = await _svc.ValidateInviteAsync(response.Token, "user@example.com");
        await _svc.ConsumeInviteAsync(invite!.Id);

        // Token should no longer validate
        var revalidated = await _svc.ValidateInviteAsync(response.Token, "user@example.com");
        revalidated.Should().BeNull("consumed token must not be reusable");
    }
}
