# The Black Sheep Hub API for .NET

Work with one StepStone agent's CRM: contacts, tasks, deals, appointments, campaigns and lead lists.

[Documentation](https://theblacksheephub.com/developers/docs) · [Get a key](https://theblacksheephub.com/developers)

## Install

```bash
git clone https://github.com/blacksheep-developers/hub-dotnet ../hub-dotnet
dotnet add reference ../hub-dotnet/src/BlackSheep.Hub.csproj
```

Needs .NET 8 or newer.

## Use it

```csharp
using BlackSheep.Hub;

var hub = new BlackSheepHub(Environment.GetEnvironmentVariable("HUB_API_KEY")!);

await foreach (var contact in hub.Contacts.AllAsync(q: "Garcia"))
{
    Console.WriteLine($"{contact.FirstName} {contact.Phone}");
}
```

A `bsk_test_` key works with made-up data. A `bsk_live_` key works with the agent's real CRM, once the agent and StepStone have approved your app. Keep keys on your server, never in a web page or a phone app.

## Add and change

```csharp
var contact = await hub.Contacts.CreateAsync(new ContactCreate { FirstName = "Ana", Email = "ana@example.com" });
await hub.Tasks.CreateAsync(new TaskCreate { Title = "Call Ana", ContactId = contact.Id, DueDate = new DateOnly(2027, 3, 4) });
await hub.Contacts.UpdateAsync(contact.Id, new ContactUpdate { City = "Waco", Clear = ["phone"] }); // Clear empties a value
```

## Errors

```csharp
try
{
    await hub.Contacts.GetAsync(404);
}
catch (HubException error)
{
    Console.WriteLine($"{error.Status} {error.Code} {error.Message} {error.RequestId}");
}
```

Calls that are safe to repeat are tried up to two more times when the Hub is busy or cannot be reached.

## Buying leads

```csharp
var key = "order-1042"; // your own order number: send it again if you retry
var order = await hub.Lists.BuyAsync(7, new BuyLeads { MaxLeads = 10 }, key);
Console.WriteLine($"{order.Bought} {order.CostCents}");
```

This spends the agent's money. The key makes sure one order is placed once, however many times you send it.

## Webhooks

```csharp
// body: the raw request body. signature: the Hub-Signature header.
var notice = WebhookEvent.Verify(body, signature, secret);
Console.WriteLine($"{notice.Type} {notice.Data.Id}");
```

An error here means the notice did not come from the Hub: answer 400 and ignore it.

## Changing this library

It is made from the API's own description, so changes made here are overwritten. Tell us about a problem in Issues. MIT license.
