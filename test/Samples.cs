// The code shown in the README and at theblacksheephub.com/developers/docs. Tested with the rest.
using BlackSheep.Hub;

internal static class Samples
{
    public static BlackSheepHub Connect()
    {
        // sample: connect
        var hub = new BlackSheepHub(Environment.GetEnvironmentVariable("HUB_API_KEY")!);
        // sample end
        return hub;
    }

    public static async Task Read(BlackSheepHub hub)
    {
        // sample: read
        await foreach (var contact in hub.Contacts.AllAsync(q: "Garcia"))
        {
            Console.WriteLine($"{contact.FirstName} {contact.Phone}");
        }
        // sample end
    }

    public static async Task Write(BlackSheepHub hub)
    {
        // sample: write
        var contact = await hub.Contacts.CreateAsync(new ContactCreate { FirstName = "Ana", Email = "ana@example.com" });
        await hub.Tasks.CreateAsync(new TaskCreate { Title = "Call Ana", ContactId = contact.Id, DueDate = new DateOnly(2027, 3, 4) });
        await hub.Contacts.UpdateAsync(contact.Id, new ContactUpdate { City = "Waco", Clear = ["phone"] }); // Clear empties a value
        // sample end
    }

    public static async Task Errors(BlackSheepHub hub)
    {
        // sample: errors
        try
        {
            await hub.Contacts.GetAsync(404);
        }
        catch (HubException error)
        {
            Console.WriteLine($"{error.Status} {error.Code} {error.Message} {error.RequestId}");
        }
        // sample end
    }

    public static async Task Buy(BlackSheepHub hub)
    {
        // sample: buy
        var key = "order-1042"; // your own order number: send it again if you retry
        var order = await hub.Lists.BuyAsync(7, new BuyLeads { MaxLeads = 10 }, key);
        Console.WriteLine($"{order.Bought} {order.CostCents}");
        // sample end
    }

    public static void Webhook(string body, string signature, string secret)
    {
        // sample: webhook
        // body: the raw request body. signature: the Hub-Signature header.
        var notice = WebhookEvent.Verify(body, signature, secret);
        Console.WriteLine($"{notice.Type} {notice.Data.Id}");
        // sample end
    }
}
