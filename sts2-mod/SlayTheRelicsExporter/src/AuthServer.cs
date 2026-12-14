using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace SlayTheRelicsExporter;

public class AuthServer
{
    private readonly Config _config;
    private readonly Func<string, Task<bool>> _openLinkAsync;

    public AuthServer(Config config, Func<string, Task<bool>>? openLinkAsync = null)
    {
        _config = config;
        _openLinkAsync = openLinkAsync ?? OpenBrowserAsync;
    }

    public async Task<bool> Authenticate()
    {
        var state = AuthUrlBuilder.GenerateState();
        string? code = null;

        var listener = new HttpListener();
        listener.Prefixes.Add($"http://localhost:{AuthUrlBuilder.Port}/");
        listener.Start();

        try
        {
            var authUrl = AuthUrlBuilder.BuildAuthUrl(state);
            var opened = await _openLinkAsync(authUrl);
            if (!opened)
            {
                Log.Warn($"[SlayTheRelicsExporter] Could not open Twitch auth URL automatically. Please open manually: {authUrl}");
            }

            while (code == null)
            {
                var ctx = await listener.GetContextAsync();
                code = HandleRequest(ctx, state);
            }
        }
        finally
        {
            listener.Stop();
        }

        return await ExchangeCode(code);
    }

    private string? HandleRequest(HttpListenerContext ctx, string state)
    {
        var request = ctx.Request;
        var response = ctx.Response;

        if (request.HttpMethod != "GET" || request.Url?.AbsolutePath != "/")
        {
            response.StatusCode = 404;
            response.Close();
            return null;
        }

        var query = request.Url.Query;
        if (string.IsNullOrEmpty(query))
        {
            var html = GetIndexHtml(state);
            var bytes = Encoding.UTF8.GetBytes(html);
            response.ContentType = "text/html; charset=utf-8";
            response.ContentLength64 = bytes.Length;
            response.OutputStream.Write(bytes, 0, bytes.Length);
            response.Close();
            return null;
        }

        var queryParams = System.Web.HttpUtility.ParseQueryString(query);
        var code = queryParams["code"];
        var returnedState = queryParams["state"];

        if (returnedState != state || string.IsNullOrEmpty(code))
        {
            response.StatusCode = 400;
            var errBytes = Encoding.UTF8.GetBytes("Invalid state parameter.");
            response.OutputStream.Write(errBytes, 0, errBytes.Length);
            response.Close();
            return null;
        }

        var successHtml = GetSuccessHtml();
        var successBytes = Encoding.UTF8.GetBytes(successHtml);
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = successBytes.Length;
        response.OutputStream.Write(successBytes, 0, successBytes.Length);
        response.Close();

        return code;
    }

    private async Task<bool> ExchangeCode(string code)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            var body = JsonSerializer.Serialize(new { code });
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var resp = await http.PostAsync($"{_config.BackendUrl}/api/v1/auth", content);
            Log.Info($"api/v1/auth status is: {resp.StatusCode}");
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var user = root.GetProperty("user").GetString();
            var token = root.GetProperty("token").GetString();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(token))
            {
                Log.Warn("[SlayTheRelicsExporter] Auth response missing user or token");
                return false;
            }

            _config.Channel = user;
            _config.AuthToken = token;
            _config.Save();

            Log.Info($"[SlayTheRelicsExporter] Authenticated as user {user}");
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Auth code exchange failed: {ex.Message}");
            return false;
        }
    }

    private static Task<bool> OpenBrowserAsync(string url)
    {
        try
        {
            if (Godot.OS.GetThreadCallerId() == Godot.OS.GetMainThreadId())
            {
                return Task.FromResult(ModHelper.OpenLink(url));
            }

            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            Godot.Callable.From(() =>
            {
                try
                {
                    tcs.TrySetResult(ModHelper.OpenLink(url));
                }
                catch (Exception ex)
                {
                    Log.Warn($"[SlayTheRelicsExporter] Failed to open browser link: {ex.Message}");
                    tcs.TrySetResult(false);
                }
            }).CallDeferred();
            return tcs.Task;
        }
        catch (Exception ex)
        {
            Log.Warn($"[SlayTheRelicsExporter] Failed to open browser: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    private static string GetIndexHtml(string state)
    {
        var authUrl = AuthUrlBuilder.BuildAuthUrl(state);
        return $"""
                <!DOCTYPE html>
                <html lang="en">
                <head><meta charset="utf-8"><title>Slay the Relics</title></head>
                <body>
                <h1>Slay the Relics Exporter</h1>
                <p>Click the link below to connect your Twitch account:</p>
                <a href="{authUrl}">Connect with Twitch</a>
                <script>window.location.href = "{authUrl}";</script>
                </body>
                </html>
                """;
    }

    private static string GetSuccessHtml()
    {
        return """
               <!DOCTYPE html>
               <html lang="en">
               <head><meta charset="utf-8"><title>Slay the Relics</title></head>
               <body>
               <h1>Slay the Relics Exporter</h1>
               <p>Successfully connected to Twitch, you may close this tab now.</p>
               </body>
               </html>
               """;
    }
}
