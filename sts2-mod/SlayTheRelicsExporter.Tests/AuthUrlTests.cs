using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace SlayTheRelicsExporter.Tests;

public class AuthUrlTests
{
    [Fact]
    public void GenerateState_ReturnsUniqueUrlSafeAsciiTokens()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < 32; i++)
        {
            var state = AuthUrlBuilder.GenerateState();
            Assert.False(string.IsNullOrEmpty(state));
            Assert.True(Ascii.IsValid(state));
            Assert.Matches("^[A-Za-z0-9_-]+$", state);
            Assert.True(seen.Add(state));
        }
    }

    [Fact]
    public void BuildAuthUrl_SatisfiesSts2WebLinkInvariants()
    {
        var state = AuthUrlBuilder.GenerateState();
        var url = AuthUrlBuilder.BuildAuthUrl(state);

        // Mirrors MegaCrit.Sts2.Core.Platform.WebLink.TryParse checks exactly.
        Assert.True(Uri.TryCreate(url, UriKind.Absolute, out var uri));
        Assert.NotNull(uri);
        Assert.Equal(Uri.UriSchemeHttps, uri!.Scheme);
        Assert.Equal("id.twitch.tv", uri.Host);
        Assert.True(Uri.IsWellFormedUriString(uri.AbsoluteUri, UriKind.Absolute));
        Assert.True(Ascii.IsValid(uri.AbsoluteUri));

        Assert.Contains("response_type=code", uri.Query, StringComparison.Ordinal);
        Assert.Contains($"client_id={AuthUrlBuilder.ClientId}", uri.Query, StringComparison.Ordinal);
        Assert.Contains($"redirect_uri={Uri.EscapeDataString(AuthUrlBuilder.RedirectUri)}", uri.Query, StringComparison.Ordinal);
        Assert.Contains("scope=user%3Aread%3Afollows", uri.Query, StringComparison.Ordinal);
        Assert.Contains($"state={state}", uri.Query, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BuildAuthUrl_EmptyState_ThrowsArgumentException(string state)
    {
        Assert.Throws<ArgumentException>(() => AuthUrlBuilder.BuildAuthUrl(state));
    }
}
