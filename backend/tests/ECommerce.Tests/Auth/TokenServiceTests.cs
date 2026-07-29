using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ECommerce.Tests.Auth;

public class TokenServiceTests
{
    private readonly TokenService _sut;

    public TokenServiceTests()
    {
        var settings = Options.Create(new JwtSettings
        {
            Issuer = "ECommerce.Tests",
            Audience = "ECommerce.Tests.Client",
            Secret = "unit-test-signing-secret-must-be-at-least-32-bytes-long",
            AccessTokenMinutes = 15,
            RefreshTokenAbsoluteDays = 7,
            RefreshTokenIdleMinutes = 30
        });

        _sut = new TokenService(settings, Mock.Of<IRefreshTokenRepository>());
    }

    [Fact]
    public void GenerateAccessToken_ProducesATokenThatExpiresInTheFuture()
    {
        var result = _sut.GenerateAccessToken(Guid.NewGuid(), "customer@example.com", ["Customer"]);

        result.AccessToken.Should().NotBeNullOrWhiteSpace();
        result.ExpiresAtUtc.Should().BeAfter(DateTimeOffset.UtcNow);
        result.ExpiresAtUtc.Should().BeBefore(DateTimeOffset.UtcNow.AddMinutes(16));
    }
}
