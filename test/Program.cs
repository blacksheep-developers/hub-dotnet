using System.Security.Cryptography;
using System.Text;
using BlackSheep.Hub;

var address = Environment.GetEnvironmentVariable("HUB_TEST_URL")!;
BlackSheepHub Client(string key = "bsk_test_full") => new(key, new HubOptions { BaseUrl = address });
var hub = Client();

static void Same<T>(T want, T got)
{
    if (!EqualityComparer<T>.Default.Equals(want, got)) { throw new InvalidOperationException($"wanted {want}, got {got}"); }
}

static async Task<HubException> Refused(Func<Task> call)
{
    try { await call(); }
    catch (HubException e) { return e; }
    throw new InvalidOperationException("it was not refused");
}

await Every.Call(hub);
await Every.Call(Client("bsk_test_empty"));

Samples.Connect();
await Examples.Run(hub);
await Samples.Read(hub);
await Samples.Write(hub);
await Samples.Errors(hub);
await Samples.Buy(hub);

var ids = new List<long>();
await foreach (var contact in hub.Contacts.AllAsync(limit: 2)) { ids.Add(contact.Id); }
Same("1,2,3,4,5", string.Join(",", ids));

var made = await hub.Contacts.CreateAsync(new ContactCreate { FirstName = "Zoë" });
Same("Zoë", made.FirstName);
Same(true, made.Phone is not null);
var changed = await hub.Contacts.UpdateAsync(3, new ContactUpdate { City = "Waco", Clear = ["phone"] });
Same(null, changed.Phone);
Same("Waco", changed.City);
Same(true, changed.Email is not null);

var error = await Refused(() => hub.Contacts.GetAsync(404));
Same((404, "not_found", "contact_id", "req_mock"), (error.Status, error.Code, error.Field, error.RequestId));
Same("unauthenticated", (await Refused(() => Client("wrong").Contacts.GetAsync(7))).Code);

Same(true, (await hub.Contacts.GetAsync(429)).Id > 0);
Same("Flaky", (await hub.Contacts.CreateAsync(new ContactCreate { FirstName = "Flaky" })).FirstName);
Same("try 1", (await Refused(() => hub.Contacts.DeleteAsync(502))).Message);

var away = new BlackSheepHub("bsk_test_x", new HubOptions { BaseUrl = "http://127.0.0.1:1", MaxRetries = 0 });
error = await Refused(() => away.Contacts.GetAsync(7));
Same((0, "connection"), (error.Status, error.Code));

const string body = """{"id":"evt_1","type":"contact.created","occurred_at":"2027-03-04T15:30:00Z","data":{"id":7}}""";
static string Sign(DateTimeOffset at)
{
    var mac = HMACSHA256.HashData(Encoding.UTF8.GetBytes("whsec"), Encoding.UTF8.GetBytes($"{at.ToUnixTimeSeconds()}.{body}"));
    return $"t={at.ToUnixTimeSeconds()},v1={Convert.ToHexString(mac).ToLowerInvariant()}";
}
var now = DateTimeOffset.UtcNow;
Samples.Webhook(body, Sign(now), "whsec");
Same(7L, WebhookEvent.Verify(body, Sign(now), "whsec").Data.Id);
foreach (var (payload, signature) in new[] { (body + " ", Sign(now)), (body, Sign(now.AddMinutes(-10))), (body, "") })
{
    Same("bad_signature", (await Refused(() => { WebhookEvent.Verify(payload, signature, "whsec"); return Task.CompletedTask; })).Code);
}

Console.WriteLine("all good");
