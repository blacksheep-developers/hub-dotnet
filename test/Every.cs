// Made by sdks/generate.py from the API description. Change that, not this.
using System.Globalization;
using BlackSheep.Hub;

internal static class Every
{
    internal static async Task Call(BlackSheepHub hub)
    {
        var at = DateTimeOffset.Parse("2027-03-04T15:30:00-06:00", CultureInfo.InvariantCulture);
        var day = new DateOnly(2027, 3, 4);
        await hub.Contacts.ListAsync(7, "0", "Zoë & Co", "Zoë & Co", "Zoë & Co", at, 7);
        await foreach (var _ in hub.Contacts.AllAsync(7, "Zoë & Co", "Zoë & Co", "Zoë & Co", at, 7)) { }
        await hub.Contacts.CreateAsync(new ContactCreate { LastName = "Zoë & Co", Email = "Zoë & Co", Phone = "Zoë & Co", PhoneSecondary = "Zoë & Co", Company = "Zoë & Co", JobTitle = "Zoë & Co", Address = "Zoë & Co", City = "Zoë & Co", State = "Zoë & Co", Zip = "Zoë & Co", Country = "Zoë & Co", Source = "Zoë & Co", MarketingChannel = "Zoë & Co", MarketingCampaign = "Zoë & Co", Notes = "Zoë & Co", Type = "Zoë & Co", Stage = "prospect", Tags = ["Zoë & Co"], DoNotContact = true, TextOptOut = true, EmailOptOut = true, FirstName = "Zoë & Co" });
        await hub.Contacts.GetAsync(7);
        await hub.Contacts.UpdateAsync(7, new ContactUpdate { LastName = "Zoë & Co", Email = "Zoë & Co", Phone = "Zoë & Co", PhoneSecondary = "Zoë & Co", Company = "Zoë & Co", JobTitle = "Zoë & Co", Address = "Zoë & Co", City = "Zoë & Co", State = "Zoë & Co", Zip = "Zoë & Co", Country = "Zoë & Co", Source = "Zoë & Co", MarketingChannel = "Zoë & Co", MarketingCampaign = "Zoë & Co", Notes = "Zoë & Co", Type = "Zoë & Co", Stage = "prospect", Tags = ["Zoë & Co"], DoNotContact = true, TextOptOut = true, EmailOptOut = true, FirstName = "Zoë & Co", AddTags = ["Zoë & Co"], RemoveTags = ["Zoë & Co"] });
        await hub.Contacts.DeleteAsync(7);
        await hub.Contacts.MergeAsync(7, new ContactMerge { DuplicateId = 7 });
        await hub.Groups.ListAsync();
        await hub.Groups.CreateAsync(new GroupCreate { Name = "Zoë & Co", Description = "Zoë & Co" });
        await hub.Groups.GetAsync(7);
        await hub.Groups.DeleteAsync(7);
        await hub.Groups.AddContactsAsync(7, new GroupAdd { ContactIds = [7] });
        await hub.Groups.RemoveContactAsync(7, 7);
        await hub.Notes.ListAsync(7);
        await hub.Notes.CreateAsync(7, new NoteCreate { Text = "Zoë & Co", Pinned = true });
        await hub.Messages.ListAsync(7, 7, "0");
        await foreach (var _ in hub.Messages.AllAsync(7, 7)) { }
        await hub.Messages.SendAsync(7, new MessageCreate { Channel = "text", Text = "Zoë & Co", Subject = "Zoë & Co" });
        await hub.Tasks.ListAsync(7, "0", "pending", 7, day);
        await foreach (var _ in hub.Tasks.AllAsync(7, "pending", 7, day)) { }
        await hub.Tasks.CreateAsync(new TaskCreate { Description = "Zoë & Co", DueDate = day, DueTime = "Zoë & Co", Priority = "low", AssignedTo = 7, Title = "Zoë & Co", ContactId = 7 });
        await hub.Tasks.PeopleAsync();
        await hub.Tasks.GetAsync(7);
        await hub.Tasks.UpdateAsync(7, new TaskUpdate { Description = "Zoë & Co", DueDate = day, DueTime = "Zoë & Co", Priority = "low", AssignedTo = 7, Title = "Zoë & Co", Completed = true });
        await hub.Tasks.DeleteAsync(7);
        await hub.Reminders.ListAsync(7, "0", true);
        await foreach (var _ in hub.Reminders.AllAsync(7, true)) { }
        await hub.Reminders.CreateAsync(new ReminderCreate { Title = "Zoë & Co", RemindAt = at, Description = "Zoë & Co", ContactId = 7, Repeats = "one_time", Email = true });
        await hub.Reminders.GetAsync(7);
        await hub.Reminders.UpdateAsync(7, new ReminderUpdate { Title = "Zoë & Co", RemindAt = at, Description = "Zoë & Co", Completed = true });
        await hub.Reminders.DeleteAsync(7);
        await hub.Pipelines.ListAsync();
        await hub.Deals.ListAsync(7, "0", 7, 7, true);
        await foreach (var _ in hub.Deals.AllAsync(7, 7, 7, true)) { }
        await hub.Deals.CreateAsync(new DealCreate { Description = "Zoë & Co", DealType = "Zoë & Co", ContactId = 7, PipelineId = 7, StageId = 7, ExpectedCloseDate = day, PropertyAddress = "Zoë & Co", PropertyCity = "Zoë & Co", PropertyStateId = 7, PropertyZip = "Zoë & Co", ArvCents = 7, AskingPriceCents = 7, RepairEstimateCents = 7, OfferCashCents = 7, BuyPriceCents = 7, ResalePriceCents = 7, ClosingCostsCents = 7, Source = "Zoë & Co", Probability = 7, Priority = "low", EarnestMoneyDueDate = day, OptionEndDate = day, InspectionDate = day, TitleCommitmentDueDate = day, TitleObjectionDueDate = day, FinancingDueDate = day, AssignmentDueDate = day, BuyerEarnestMoneyDueDate = day, AToBClosingDate = day, BToCClosingDate = day, DatesDone = ["earnest_money_due_date"], Title = "Zoë & Co", ValueCents = 7 });
        await hub.Deals.GetAsync(7);
        await hub.Deals.UpdateAsync(7, new DealUpdate { Description = "Zoë & Co", DealType = "Zoë & Co", ContactId = 7, PipelineId = 7, StageId = 7, ExpectedCloseDate = day, PropertyAddress = "Zoë & Co", PropertyCity = "Zoë & Co", PropertyStateId = 7, PropertyZip = "Zoë & Co", ArvCents = 7, AskingPriceCents = 7, RepairEstimateCents = 7, OfferCashCents = 7, BuyPriceCents = 7, ResalePriceCents = 7, ClosingCostsCents = 7, Source = "Zoë & Co", Probability = 7, Priority = "low", EarnestMoneyDueDate = day, OptionEndDate = day, InspectionDate = day, TitleCommitmentDueDate = day, TitleObjectionDueDate = day, FinancingDueDate = day, AssignmentDueDate = day, BuyerEarnestMoneyDueDate = day, AToBClosingDate = day, BToCClosingDate = day, DatesDone = ["earnest_money_due_date"], Title = "Zoë & Co", ValueCents = 7 });
        await hub.Deals.DeleteAsync(7);
        await hub.Appointments.ListAsync(7, "0", 7, "set", at);
        await foreach (var _ in hub.Appointments.AllAsync(7, 7, "set", at)) { }
        await hub.Appointments.CreateAsync(new AppointmentCreate { ContactId = 7, StartsAt = at, Place = "Zoë & Co", Note = "Zoë & Co", TellContact = true });
        await hub.Appointments.GetAsync(7);
        await hub.Appointments.MoveAsync(7, new AppointmentMove { StartsAt = at });
        await hub.Appointments.CancelAsync(7);
        await hub.Campaigns.ListAsync();
        await hub.Campaigns.ListContactsAsync(7, 7, "0");
        await foreach (var _ in hub.Campaigns.ListContactsAllAsync(7, 7)) { }
        await hub.Campaigns.AddContactAsync(7, new CampaignAdd { ContactId = 7 });
        await hub.Campaigns.StopContactAsync(7, 7);
        await hub.Lists.ListAsync();
        await hub.Lists.ListContactsAsync(7, 7, "0");
        await foreach (var _ in hub.Lists.ListContactsAllAsync(7, 7)) { }
        await hub.Lists.BuyAsync(7, new BuyLeads { MaxLeads = 7 });
        await hub.Homes.AnalyzeDealAsync(new DealQuestion { Address = "Zoë & Co", PriceCents = 7, RepairsCents = 7, ArvCents = 7, AsIsCents = 7, RentCents = 7, Condition = "A", Beds = 7, Baths = 1.5, Sqft = 7, YearBuilt = 7 });
        await hub.Homes.GetPropertyRecordAsync(new RecordQuestion { Address = "Zoë & Co", Zip = "Zoë & Co" });
        await hub.Account.MeAsync();
        await hub.Account.ProfileAsync();
        await hub.Transactions.ListAsync("open", 7, "0");
        await foreach (var _ in hub.Transactions.AllAsync("open", 7)) { }
        await hub.Events.ListAsync();
        await hub.Classes.ListAsync();
        await hub.Reports.KpisAsync("Zoë & Co", "Zoë & Co", "Zoë & Co");
        await hub.Reports.MarketingAsync("source", "30_days");
        await hub.Reports.MailCampaignsAsync(7, "0", "draft");
        await foreach (var _ in hub.Reports.MailCampaignsAllAsync(7, "draft")) { }
        await hub.Reports.MailCampaignAsync(7);
        await hub.Webhooks.ListAsync();
        await hub.Webhooks.CreateAsync(new WebhookCreate { Url = "Zoë & Co", Events = ["Zoë & Co"] });
        await hub.Webhooks.DeleteAsync(7);
        await hub.Webhooks.EnableAsync(7);
        await hub.Webhooks.TestAsync(7);
        await hub.Webhooks.DeliveriesAsync(7, 7, "0");
        await foreach (var _ in hub.Webhooks.DeliveriesAllAsync(7, 7)) { }
    }
}
