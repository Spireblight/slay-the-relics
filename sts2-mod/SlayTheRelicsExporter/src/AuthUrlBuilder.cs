using System;
using System.Security.Cryptography;

namespace SlayTheRelicsExporter;

public static class AuthUrlBuilder
{
    public const int Port = 49000;
    public const string RedirectUri = "http://localhost:49000";
    public const string ClientId = "ebkycs9lir8pbic2r0b7wa6bg6n7ua";

    public static string GenerateState()
    {
        var bytes = new byte[24];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }

    public static string BuildAuthUrl(string state)
    {
        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("OAuth state must not be empty.", nameof(state));

        return $"https://id.twitch.tv/oauth2/authorize?response_type=code&client_id={ClientId}&redirect_uri={Uri.EscapeDataString(RedirectUri)}&scope=user%3Aread%3Afollows&state={Uri.EscapeDataString(state)}";
    }
}
