using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace BlackSheep.Hub;

/// <summary>The API said no, or could not be reached (then Status is 0 and Code is "connection").</summary>
public sealed class HubException : Exception
{
    public HubException(string message, int status = 0, string code = "connection", string? field = null,
        string? requestId = null, Exception? cause = null) : base(message, cause)
    {
        Status = status;
        Code = code;
        Field = field;
        RequestId = requestId;
    }

    public int Status { get; }
    public string Code { get; }
    /// <summary>The value that was refused, if one was.</summary>
    public string? Field { get; }
    /// <summary>Send this to us with a question.</summary>
    public string? RequestId { get; }
}

/// <summary>One page of a list.</summary>
public interface IPage<T>
{
    IReadOnlyList<T> Data { get; }
    string? NextCursor { get; }
}

/// <summary>A change that can also empty values.</summary>
public abstract record Patch
{
    /// <summary>Names of values to empty, as the API spells them: "due_date".</summary>
    [JsonIgnore]
    public IReadOnlyList<string> Clear { get; init; } = [];
}

public sealed class HubOptions
{
    public const string DefaultBaseUrl = "https://theblacksheephub.com/api/developer/v1";
    public string BaseUrl { get; init; } = DefaultBaseUrl;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
    /// <summary>Extra tries when that is safe.</summary>
    public int MaxRetries { get; init; } = 2;
    /// <summary>Your own client. It must not follow redirects.</summary>
    public HttpClient? HttpClient { get; init; }
}

internal sealed class Transport
{
    internal const string Version = "1.2.0";
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private static readonly HttpClient Shared = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    })
    { Timeout = System.Threading.Timeout.InfiniteTimeSpan };

    private readonly string _apiKey;
    private readonly HubOptions _options;
    private readonly HttpClient _client;

    internal Transport(string apiKey, HubOptions? options)
    {
        ArgumentException.ThrowIfNullOrEmpty(apiKey);
        _apiKey = apiKey;
        _options = options ?? new HubOptions();
        _client = _options.HttpClient ?? Shared;
    }

    internal static string NewKey() => Guid.NewGuid().ToString();

    internal static string Query(params (string Name, object? Value)[] asked)
    {
        var parts = asked.Where(a => a.Value is not null)
            .Select(a => $"{a.Name}={Uri.EscapeDataString(Plain(a.Value!))}").ToList();
        return parts.Count == 0 ? "" : "?" + string.Join("&", parts);
    }

    private static string Plain(object value) => value switch
    {
        bool b => b ? "true" : "false",
        DateTimeOffset or DateOnly => ((IFormattable)value).ToString("O", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };

    internal async Task<T> Send<T>(HttpMethod method, string path, object? body, string? key, CancellationToken cancel)
    {
        var text = await Send(method, path, body, key, cancel).ConfigureAwait(false);
        return JsonSerializer.Deserialize<T>(text, Json)
            ?? throw new HubException("The Black Sheep Hub sent an empty answer.", 200, "server_error");
    }

    internal async Task<string> Send(HttpMethod method, string path, object? body, string? key, CancellationToken cancel)
    {
        var sent = body is null ? null : Encode(body);
        var repeatable = method == HttpMethod.Get || method == HttpMethod.Patch || key is not null;
        for (var tried = 0; ; tried++)
        {
            var last = tried >= _options.MaxRetries;
            int status;
            string text;
            string? requestId;
            var wait = 0;
            try
            {
                using var request = new HttpRequestMessage(method, _options.BaseUrl.TrimEnd('/') + path);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
                request.Headers.Accept.ParseAdd("application/json");
                request.Headers.UserAgent.ParseAdd($"blacksheep-hub-dotnet/{Version}");
                if (key is not null) { request.Headers.TryAddWithoutValidation("Idempotency-Key", key); }
                if (sent is not null) { request.Content = new StringContent(sent, Encoding.UTF8, "application/json"); }
                using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel);
                limit.CancelAfter(_options.Timeout);
                using var response = await _client.SendAsync(request, limit.Token).ConfigureAwait(false);
                text = await response.Content.ReadAsStringAsync(limit.Token).ConfigureAwait(false);
                status = (int)response.StatusCode;
                if (response.IsSuccessStatusCode) { return text; }
                requestId = response.Headers.TryGetValues("X-Request-Id", out var ids) ? ids.FirstOrDefault() : null;
                wait = (int)(response.Headers.RetryAfter?.Delta?.TotalSeconds ?? 0);
            }
            catch (Exception cause) when (!cancel.IsCancellationRequested
                && cause is HttpRequestException or IOException or OperationCanceledException)
            {
                cancel.ThrowIfCancellationRequested();
                if (last || !repeatable) { throw new HubException("Could not reach the Black Sheep Hub.", cause: cause); }
                await Task.Delay(500 << tried, cancel).ConfigureAwait(false);
                continue;
            }
            var again = status is 429 or 503 || (repeatable && status is 502 or 504);
            if (!again || last || wait > 60) { throw Refusal(status, text, requestId); }
            await Task.Delay(wait > 0 ? wait * 1000 : 500 << tried, cancel).ConfigureAwait(false);
        }
    }

    internal async IAsyncEnumerable<T> Pages<TPage, T>(Func<string?, string> path,
        [EnumeratorCancellation] CancellationToken cancel) where TPage : IPage<T>
    {
        string? cursor = null;
        do
        {
            var page = await Send<TPage>(HttpMethod.Get, path(cursor), null, null, cancel).ConfigureAwait(false);
            foreach (var row in page.Data) { yield return row; }
            cursor = page.NextCursor;
        } while (!string.IsNullOrEmpty(cursor));
    }

    private static string Encode(object body)
    {
        if (body is not Patch { Clear.Count: > 0 } patch) { return JsonSerializer.Serialize(body, body.GetType(), Json); }
        var all = JsonSerializer.SerializeToNode(body, body.GetType(), Json)!.AsObject();
        foreach (var name in patch.Clear) { all[name] = null; }
        return all.ToJsonString();
    }

    private static HubException Refusal(int status, string text, string? requestId)
    {
        JsonNode? error = null;
        try { error = JsonNode.Parse(text)?["error"]; }
        catch (Exception e) when (e is JsonException or InvalidOperationException) { /* not ours: a proxy's page */ }
        return new HubException((string?)error?["message"] ?? $"The Black Sheep Hub answered {status}.", status,
            (string?)error?["code"] ?? "server_error", (string?)error?["field"], (string?)error?["request_id"] ?? requestId);
    }
}

public sealed record WebhookData(long? Id);

/// <summary>One notice the Hub sent you.</summary>
public sealed record WebhookEvent(string Id, string Type, DateTimeOffset OccurredAt, WebhookData Data)
{
    /// <summary>Check that a webhook came from the Hub, and read it. The payload is the raw request body,
    /// before any JSON parsing. Throws <see cref="HubException"/> when it is not ours.</summary>
    public static WebhookEvent Verify(string payload, string signature, string secret,
        TimeSpan? tolerance = null, DateTimeOffset? now = null)
    {
        static HubException Bad(string why) => new(why, code: "bad_signature");
        string at = "", given = "";
        foreach (var part in (signature ?? "").Split(','))
        {
            var pair = part.Trim().Split('=', 2);
            if (pair.Length == 2 && pair[0] == "t") { at = pair[1]; }
            if (pair.Length == 2 && pair[0] == "v1") { given = pair[1]; }
        }
        if (!long.TryParse(at, NumberStyles.None, CultureInfo.InvariantCulture, out var sent) || given.Length != 64)
        {
            throw Bad("The Hub-Signature header is missing or not readable.");
        }
        var want = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes($"{at}.{payload}")));
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(want.ToLowerInvariant()), Encoding.ASCII.GetBytes(given)))
        {
            throw Bad("The signature does not match.");
        }
        var age = (now ?? DateTimeOffset.UtcNow) - DateTimeOffset.FromUnixTimeSeconds(sent);
        if (age.Duration() > (tolerance ?? TimeSpan.FromMinutes(5))) { throw Bad("The webhook is too old."); }
        return JsonSerializer.Deserialize<WebhookEvent>(payload, Transport.Json)!;
    }
}
