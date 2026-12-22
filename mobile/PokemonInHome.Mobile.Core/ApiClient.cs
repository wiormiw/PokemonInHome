using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PokemonInHome.Mobile;

/// <summary>Talks to the server, and keeps the session fresh. The access token lives for 15 minutes.</summary>
public sealed class ApiClient(HttpClient http, ISessionStore store) : IDisposable
{
    private static readonly TimeSpan Early = TimeSpan.FromSeconds(30);
    private readonly SemaphoreSlim _one = new(1, 1);
    private Session? _session;
    private bool _isRead;

    /// <summary>The server does not know this session any more, or the player left.</summary>
    public event Action? SignedOut;

    public async Task<Session?> SessionAsync()
    {
        if (!_isRead)
        {
            _session = await store.ReadAsync().ConfigureAwait(false);
            _isRead = true;
        }
        return _session;
    }

    public async Task SignInAsync(string server, string email, string password)
    {
        var tokens = await ReadAsync<Tokens>(await SendAsync(HttpMethod.Post, server, "/auth/login?bearer=true", new LoginRequest(email, password), null).ConfigureAwait(false)).ConfigureAwait(false);
        await KeepAsync(server, tokens).ConfigureAwait(false);
    }

    public async Task RegisterAsync(string server, RegisterRequest request)
    {
        using var response = await SendAsync(HttpMethod.Post, server, "/auth/register", request, null).ConfigureAwait(false);
        await ThrowIfRefusedAsync(response).ConfigureAwait(false);
    }

    public async Task SignOutAsync()
    {
        await _one.WaitAsync().ConfigureAwait(false);
        try
        {
            await ForgetAsync().ConfigureAwait(false);
        }
        finally
        {
            _one.Release();
        }
    }

    public Task<T> GetAsync<T>(string path) => AskAsync<T>(HttpMethod.Get, path, null);

    public Task<T> PostAsync<T>(string path, object? body = null) => AskAsync<T>(HttpMethod.Post, path, body);

    public Task PostAsync(string path, object? body = null) => AskAsync(HttpMethod.Post, path, body);

    public Task PutAsync(string path, object body) => AskAsync(HttpMethod.Put, path, body);

    public Task DeleteAsync(string path) => AskAsync(HttpMethod.Delete, path, null);

    /// <summary>A token that works. Null without a session. The one that the server refused never comes back.</summary>
    public async Task<string?> TokenAsync(string? refused = null)
    {
        await _one.WaitAsync().ConfigureAwait(false);
        try
        {
            if (await SessionAsync().ConfigureAwait(false) is not { } session) return null;
            if (session.AccessToken != refused && session.ExpiresAt - Early > DateTimeOffset.UtcNow) return session.AccessToken;

            using var response = await SendAsync(HttpMethod.Post, session.Server, "/auth/refresh", new RefreshRequest(session.RefreshToken), null).ConfigureAwait(false);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                await ForgetAsync().ConfigureAwait(false);
                return null;
            }
            var tokens = await ReadAsync<Tokens>(response).ConfigureAwait(false);
            await KeepAsync(session.Server, tokens).ConfigureAwait(false);
            return tokens.AccessToken;
        }
        finally
        {
            _one.Release();
        }
    }

    public void Dispose() => _one.Dispose();

    private async Task<T> AskAsync<T>(HttpMethod method, string path, object? body)
    {
        using var response = await SignedAsync(method, path, body).ConfigureAwait(false);
        return await ReadAsync<T>(response).ConfigureAwait(false);
    }

    private async Task AskAsync(HttpMethod method, string path, object? body)
    {
        using var response = await SignedAsync(method, path, body).ConfigureAwait(false);
        await ThrowIfRefusedAsync(response).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SignedAsync(HttpMethod method, string path, object? body)
    {
        var token = await TokenAsync().ConfigureAwait(false) ?? throw Over();
        var response = await SendAsync(method, _session!.Server, path, body, token).ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.Unauthorized) return response;

        // The server did nothing with a question that it refused, so asking again is safe.
        response.Dispose();
        token = await TokenAsync(refused: token).ConfigureAwait(false) ?? throw Over();
        return await SendAsync(method, _session!.Server, path, body, token).ConfigureAwait(false);
    }

    private static ApiException Over() => new((int)HttpStatusCode.Unauthorized, "unauthorized", "Sign in again");

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string server, string path, object? body, string? token)
    {
        using var request = new HttpRequestMessage(method, $"{server}/api{path}");
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) request.Content = JsonContent.Create(body, GameJson.Default.GetTypeInfo(body.GetType())!);
        try
        {
            return await http.SendAsync(request).ConfigureAwait(false);
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or IOException)
        {
            throw new ApiException(0, "offline", "No answer from the server. Is this device online?");
        }
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        await ThrowIfRefusedAsync(response).ConfigureAwait(false);
        try
        {
            return (T)(await response.Content.ReadFromJsonAsync(typeof(T), GameJson.Default).ConfigureAwait(false))!;
        }
        catch (Exception error) when (error is JsonException or NotSupportedException)
        {
            // For example the sign-in page of a hotel.
            throw new ApiException((int)response.StatusCode, "", "That address is not a Pokémon in Home server");
        }
    }

    private static async Task ThrowIfRefusedAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        Problem? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync(GameJson.Default.Problem).ConfigureAwait(false);
        }
        catch (Exception error) when (error is JsonException or NotSupportedException)
        {
            // Something in front of the server answered. The status says enough.
        }
        var status = (int)response.StatusCode;
        var words = status switch
        {
            429 => "That was a lot at once. Wait a minute",
            >= 500 => "The game has a problem on its side",
            _ => problem?.Errors?.Values.FirstOrDefault()?.FirstOrDefault() ?? problem?.Detail ?? problem?.Title ?? "The game did not understand that",
        };
        throw new ApiException(status, problem?.Code ?? "", words.TrimEnd('.'));
    }

    private async Task KeepAsync(string server, Tokens tokens)
    {
        _session = new Session(server, tokens.AccessToken, tokens.RefreshToken, DateTimeOffset.UtcNow.AddSeconds(tokens.ExpiresIn));
        _isRead = true;
        await store.WriteAsync(_session).ConfigureAwait(false);
    }

    private async Task ForgetAsync()
    {
        _session = null;
        _isRead = true;
        await store.WriteAsync(null).ConfigureAwait(false);
        SignedOut?.Invoke();
    }
}
