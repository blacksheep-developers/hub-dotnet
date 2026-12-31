// Made by sdks/generate.py from the API description. Change that, not this.
#nullable enable
using System.Text.Json.Nodes;

namespace BlackSheep.Hub;

public sealed record Appointment
{
    public required long Id { get; init; }
    public required long ContactId { get; init; }
    public required DateTimeOffset StartsAt { get; init; }
    public required long Minutes { get; init; }
    public required string Place { get; init; }
    public required string Note { get; init; }
    /// <summary>One of: set, canceled.</summary>
    public required string Status { get; init; }
    /// <summary>One of: agent, contact.</summary>
    public required string BookedBy { get; init; }
    public required bool TellContact { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record AppointmentCreate
{
    public required long ContactId { get; init; }
    /// <summary>With an offset: 2027-02-03T09:00:00-06:00</summary>
    public required DateTimeOffset StartsAt { get; init; }
    public string? Place { get; init; }
    /// <summary>For the agent. The contact never sees it.</summary>
    public string? Note { get; init; }
    /// <summary>Text or email the contact as the agent, now and before the visit</summary>
    public bool? TellContact { get; init; }
}

public sealed record AppointmentMove : Patch
{
    public required DateTimeOffset StartsAt { get; init; }
}

public sealed record AppointmentPage : IPage<Appointment>
{
    public required IReadOnlyList<Appointment> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record BuyLeads
{
    /// <summary>The most to buy now</summary>
    public required long MaxLeads { get; init; }
}

public sealed record Campaign
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    /// <summary>Only an active campaign sends anything</summary>
    public required string Status { get; init; }
    public required long ActiveContacts { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record CampaignAdd
{
    public required long ContactId { get; init; }
}

public sealed record CampaignContact
{
    public required long Id { get; init; }
    public required long CampaignId { get; init; }
    public required long ContactId { get; init; }
    public required string Status { get; init; }
    public long? NextStep { get; init; }
    public DateTimeOffset? NextStepAt { get; init; }
    public DateTimeOffset? StartedAt { get; init; }
}

public sealed record CampaignContactPage : IPage<CampaignContact>
{
    public required IReadOnlyList<CampaignContact> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record CampaignList : IPage<Campaign>
{
    public required IReadOnlyList<Campaign> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record CeClass
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public string? TrecNumber { get; init; }
    public required double CeHours { get; init; }
    public string? Instructor { get; init; }
    public DateTimeOffset? StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public required string Timezone { get; init; }
    public string? Format { get; init; }
    /// <summary>The public price. StepStone agents attend free.</summary>
    public required long PriceCents { get; init; }
    public long? SpotsLeft { get; init; }
    public string? Place { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public required string Url { get; init; }
}

public sealed record CeClassList : IPage<CeClass>
{
    public required IReadOnlyList<CeClass> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Contact
{
    public required long Id { get; init; }
    public required string FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? PhoneSecondary { get; init; }
    public string? Company { get; init; }
    public string? JobTitle { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public string? Country { get; init; }
    public string? Source { get; init; }
    public required string Type { get; init; }
    public string? Notes { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public string? Stage { get; init; }
    /// <summary>Do not call, text or email this person</summary>
    public required bool DoNotContact { get; init; }
    /// <summary>Fields the Hub has a value for but cannot share, such as a skip traced phone</summary>
    public required IReadOnlyList<string> Withheld { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}

public sealed record ContactCreate
{
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? PhoneSecondary { get; init; }
    public string? Company { get; init; }
    public string? JobTitle { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public string? Country { get; init; }
    /// <summary>Where this person came from</summary>
    public string? Source { get; init; }
    public string? Notes { get; init; }
    /// <summary>Buyer, Seller, Lead and so on</summary>
    public string? Type { get; init; }
    public required string FirstName { get; init; }
}

public sealed record ContactPage : IPage<Contact>
{
    public required IReadOnlyList<Contact> Data { get; init; }
    /// <summary>Send as `cursor` for the next page</summary>
    public string? NextCursor { get; init; }
}

/// <summary>Send only what changes.</summary>
public sealed record ContactUpdate : Patch
{
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? PhoneSecondary { get; init; }
    public string? Company { get; init; }
    public string? JobTitle { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public string? Country { get; init; }
    /// <summary>Where this person came from</summary>
    public string? Source { get; init; }
    public string? Notes { get; init; }
    /// <summary>Buyer, Seller, Lead and so on</summary>
    public string? Type { get; init; }
    public string? FirstName { get; init; }
}

public sealed record Deal
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public string? DealType { get; init; }
    public string? Status { get; init; }
    public long? ContactId { get; init; }
    public long? PipelineId { get; init; }
    public long? StageId { get; init; }
    public string? StageName { get; init; }
    /// <summary>One of: open, won, lost.</summary>
    public required string Outcome { get; init; }
    public required long ValueCents { get; init; }
    public DateOnly? ExpectedCloseDate { get; init; }
    public string? PropertyAddress { get; init; }
    public string? PropertyCity { get; init; }
    public long? PropertyStateId { get; init; }
    public string? PropertyZip { get; init; }
    public long? ArvCents { get; init; }
    public long? AskingPriceCents { get; init; }
    public long? RepairEstimateCents { get; init; }
    public long? OfferCashCents { get; init; }
    public string? Source { get; init; }
    public long? Probability { get; init; }
    public string? Priority { get; init; }
    public DateOnly? EarnestMoneyDueDate { get; init; }
    public DateOnly? OptionEndDate { get; init; }
    public DateOnly? InspectionDate { get; init; }
    public DateOnly? TitleCommitmentDueDate { get; init; }
    public DateOnly? TitleObjectionDueDate { get; init; }
    public DateOnly? FinancingDueDate { get; init; }
    public DateOnly? AssignmentDueDate { get; init; }
    public DateOnly? BuyerEarnestMoneyDueDate { get; init; }
    public required IReadOnlyList<string> DatesDone { get; init; }
    public required bool Archived { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}

public sealed record DealAnalysis
{
    public required string Address { get; init; }
    /// <summary>One of: A, B, C, D, F.</summary>
    public required string Condition { get; init; }
    /// <summary>Worth fixed up</summary>
    public Estimate? Arv { get; init; }
    /// <summary>Worth today</summary>
    public Estimate? AsIs { get; init; }
    /// <summary>Rent a month</summary>
    public Estimate? Rent { get; init; }
    public required Repairs Repairs { get; init; }
    /// <summary>One of: wholesale, flip, rental, wrap.</summary>
    public string? BestPlan { get; init; }
    public required IReadOnlyList<PlanResult> Plans { get; init; }
    /// <summary>What to send for a fuller answer</summary>
    public required IReadOnlyList<string> Missing { get; init; }
    /// <summary>Words to show a person beside the figures</summary>
    public required IReadOnlyList<string> Notes { get; init; }
}

public sealed record DealCreate
{
    public string? Description { get; init; }
    public string? DealType { get; init; }
    public long? ContactId { get; init; }
    /// <summary>Leave out for the agent's default</summary>
    public long? PipelineId { get; init; }
    /// <summary>Leave out for the first stage</summary>
    public long? StageId { get; init; }
    public DateOnly? ExpectedCloseDate { get; init; }
    public string? PropertyAddress { get; init; }
    public string? PropertyCity { get; init; }
    /// <summary>Texas is 51</summary>
    public long? PropertyStateId { get; init; }
    public string? PropertyZip { get; init; }
    public long? ArvCents { get; init; }
    public long? AskingPriceCents { get; init; }
    public long? RepairEstimateCents { get; init; }
    public long? OfferCashCents { get; init; }
    public string? Source { get; init; }
    public long? Probability { get; init; }
    /// <summary>One of: low, medium, high, urgent.</summary>
    public string? Priority { get; init; }
    /// <summary>Earnest money and option fee</summary>
    public DateOnly? EarnestMoneyDueDate { get; init; }
    /// <summary>End of the option period</summary>
    public DateOnly? OptionEndDate { get; init; }
    /// <summary>Inspection or walkthrough</summary>
    public DateOnly? InspectionDate { get; init; }
    /// <summary>Title commitment</summary>
    public DateOnly? TitleCommitmentDueDate { get; init; }
    /// <summary>Title objections</summary>
    public DateOnly? TitleObjectionDueDate { get; init; }
    /// <summary>Financing approval</summary>
    public DateOnly? FinancingDueDate { get; init; }
    /// <summary>Assignment signed by</summary>
    public DateOnly? AssignmentDueDate { get; init; }
    /// <summary>Your buyer's earnest money</summary>
    public DateOnly? BuyerEarnestMoneyDueDate { get; init; }
    /// <summary>The dates already met. Replaces the list</summary>
    public IReadOnlyList<string>? DatesDone { get; init; }
    public required string Title { get; init; }
    public long? ValueCents { get; init; }
}

public sealed record DealPage : IPage<Deal>
{
    public required IReadOnlyList<Deal> Data { get; init; }
    public string? NextCursor { get; init; }
}

/// <summary>Only the address is needed. Anything you send is used instead of our own figure.</summary>
public sealed record DealQuestion
{
    /// <summary>Street, city and ZIP code: 100 Sample St, Austin, TX 78701</summary>
    public required string Address { get; init; }
    /// <summary>What you would pay for it</summary>
    public long? PriceCents { get; init; }
    /// <summary>Repairs to make it like new, before any cushion. The agent's cushion, 10% unless they changed it, is added.</summary>
    public long? RepairsCents { get; init; }
    /// <summary>Worth fixed up</summary>
    public long? ArvCents { get; init; }
    /// <summary>Worth today</summary>
    public long? AsIsCents { get; init; }
    /// <summary>Rent a month</summary>
    public long? RentCents { get; init; }
    /// <summary>A is like new, C needs cosmetic work, F is a gut job. One of: A, B, C, D, F.</summary>
    public string? Condition { get; init; }
    public long? Beds { get; init; }
    public double? Baths { get; init; }
    public long? Sqft { get; init; }
    public long? YearBuilt { get; init; }
}

/// <summary>Send only what changes. null empties a field.</summary>
public sealed record DealUpdate : Patch
{
    public string? Description { get; init; }
    public string? DealType { get; init; }
    public long? ContactId { get; init; }
    /// <summary>Leave out for the agent's default</summary>
    public long? PipelineId { get; init; }
    /// <summary>Leave out for the first stage</summary>
    public long? StageId { get; init; }
    public DateOnly? ExpectedCloseDate { get; init; }
    public string? PropertyAddress { get; init; }
    public string? PropertyCity { get; init; }
    /// <summary>Texas is 51</summary>
    public long? PropertyStateId { get; init; }
    public string? PropertyZip { get; init; }
    public long? ArvCents { get; init; }
    public long? AskingPriceCents { get; init; }
    public long? RepairEstimateCents { get; init; }
    public long? OfferCashCents { get; init; }
    public string? Source { get; init; }
    public long? Probability { get; init; }
    /// <summary>One of: low, medium, high, urgent.</summary>
    public string? Priority { get; init; }
    /// <summary>Earnest money and option fee</summary>
    public DateOnly? EarnestMoneyDueDate { get; init; }
    /// <summary>End of the option period</summary>
    public DateOnly? OptionEndDate { get; init; }
    /// <summary>Inspection or walkthrough</summary>
    public DateOnly? InspectionDate { get; init; }
    /// <summary>Title commitment</summary>
    public DateOnly? TitleCommitmentDueDate { get; init; }
    /// <summary>Title objections</summary>
    public DateOnly? TitleObjectionDueDate { get; init; }
    /// <summary>Financing approval</summary>
    public DateOnly? FinancingDueDate { get; init; }
    /// <summary>Assignment signed by</summary>
    public DateOnly? AssignmentDueDate { get; init; }
    /// <summary>Your buyer's earnest money</summary>
    public DateOnly? BuyerEarnestMoneyDueDate { get; init; }
    /// <summary>The dates already met. Replaces the list</summary>
    public IReadOnlyList<string>? DatesDone { get; init; }
    public string? Title { get; init; }
    public long? ValueCents { get; init; }
}

public sealed record Delivery
{
    public required long Id { get; init; }
    public required string EventId { get; init; }
    public required string Event { get; init; }
    /// <summary>One of: pending, delivered, failed.</summary>
    public required string Status { get; init; }
    public required long Attempts { get; init; }
    /// <summary>The HTTP status you answered</summary>
    public long? LastResponse { get; init; }
    public DateTimeOffset? NextAttemptAt { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record DeliveryPage : IPage<Delivery>
{
    public required IReadOnlyList<Delivery> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Estimate
{
    public required long Cents { get; init; }
    public long? LowCents { get; init; }
    public long? HighCents { get; init; }
    /// <summary>sales: homes sold or leased nearby. county: the county's value. hud: HUD's fair rent. investor_rule: what a cash investor would pay. sent: your own. One of: sales, county, hud, investor_rule, sent.</summary>
    public required string Basis { get; init; }
    /// <summary>How many sales or leases, when basis is sales</summary>
    public long? BasedOn { get; init; }
}

public sealed record Event
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public string? Kind { get; init; }
    public string? DescriptionHtml { get; init; }
    public required string Format { get; init; }
    public DateTimeOffset? StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public required string Timezone { get; init; }
    public string? Market { get; init; }
    public string? Place { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public required long PriceCents { get; init; }
    public required bool HasCeCredit { get; init; }
    public required string Url { get; init; }
}

public sealed record EventList : IPage<Event>
{
    public required IReadOnlyList<Event> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Group
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required long ContactCount { get; init; }
}

public sealed record GroupAdd
{
    public required IReadOnlyList<long> ContactIds { get; init; }
}

public sealed record GroupCreate
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public sealed record GroupList : IPage<Group>
{
    public required IReadOnlyList<Group> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record LeadList
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required string Kind { get; init; }
    public required string Status { get; init; }
    public required long ContactCount { get; init; }
    /// <summary>What one more lead costs, or null</summary>
    public long? PriceCents { get; init; }
    public required bool CanBuy { get; init; }
}

public sealed record LeadListPage : IPage<LeadList>
{
    public required IReadOnlyList<LeadList> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Me
{
    public required string App { get; init; }
    /// <summary>One of: live, test.</summary>
    public required string Mode { get; init; }
    /// <summary>null for a test key</summary>
    public long? AgentId { get; init; }
    public required IReadOnlyList<string> Permissions { get; init; }
    public required long MonthlyCapCents { get; init; }
    public required long SpentThisMonthCents { get; init; }
}

public sealed record NewWebhook
{
    public required long Id { get; init; }
    public required string Url { get; init; }
    public required IReadOnlyList<string> Events { get; init; }
    /// <summary>One of: active, disabled.</summary>
    public required string Status { get; init; }
    public DateTimeOffset? FailingSince { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    /// <summary>Signs every notice. Shown this once.</summary>
    public required string Secret { get; init; }
}

public sealed record Note
{
    public required long Id { get; init; }
    public required long ContactId { get; init; }
    public required string Text { get; init; }
    public required bool Pinned { get; init; }
    public required string Author { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record NoteCreate
{
    public required string Text { get; init; }
    /// <summary>Keep it above the other notes</summary>
    public bool? Pinned { get; init; }
}

public sealed record NoteList : IPage<Note>
{
    public required IReadOnlyList<Note> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Ping
{
    public required string EventId { get; init; }
}

public sealed record Pipeline
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required bool IsDefault { get; init; }
    public required bool IsShared { get; init; }
    /// <summary>True for the agent's own deals, such as wholesale, not a client's</summary>
    public required bool IsOwnDeals { get; init; }
    public required IReadOnlyList<Stage> Stages { get; init; }
}

public sealed record PipelineList : IPage<Pipeline>
{
    public required IReadOnlyList<Pipeline> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record PlanResult
{
    /// <summary>One of: wholesale, flip, rental, wrap.</summary>
    public required string Plan { get; init; }
    /// <summary>Against the agent's own targets. One of: A, B, C, D, F.</summary>
    public string? Grade { get; init; }
    /// <summary>After every cost, over the whole plan: for a rental, the years it is kept</summary>
    public long? ProfitCents { get; init; }
    /// <summary>Cash each month, for a rental or a wrap</summary>
    public long? MonthlyCents { get; init; }
    public long? CashNeededCents { get; init; }
    /// <summary>A year's cash on the cash left in</summary>
    public double? CashOnCashPct { get; init; }
    /// <summary>How long the plan runs</summary>
    public long? Months { get; init; }
    /// <summary>The most to pay and still meet the agent's targets</summary>
    public long? MaxPriceCents { get; init; }
    /// <summary>What is missing, when there is no result</summary>
    public string? WhyNot { get; init; }
}

public sealed record Profile
{
    public required long Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Name { get; init; }
    public required string Title { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string LicenseNumber { get; init; }
    public required string Bio { get; init; }
    public string? PhotoUrl { get; init; }
}

public sealed record PropertyRecord
{
    public required string County { get; init; }
    public required string Address { get; init; }
    public string? City { get; init; }
    public string? Zip { get; init; }
    public string? OwnerName { get; init; }
    /// <summary>The county hides this owner</summary>
    public required bool Confidential { get; init; }
    public string? MailingAddress { get; init; }
    public string? MailingCity { get; init; }
    public string? MailingState { get; init; }
    public string? MailingZip { get; init; }
    public long? YearBuilt { get; init; }
    public long? LivingSqft { get; init; }
    public double? LandAcres { get; init; }
    /// <summary>The county's value</summary>
    public long? MarketValueCents { get; init; }
    public long? TaxYear { get; init; }
    /// <summary>When the county's file is from</summary>
    public DateOnly? AsOf { get; init; }
}

public sealed record Purchase
{
    public required long ListId { get; init; }
    public required long Requested { get; init; }
    public required long Bought { get; init; }
    /// <summary>Found, but already in the agent's contacts: free</summary>
    public required long AlreadyYours { get; init; }
    public required long PriceCents { get; init; }
    public required long CostCents { get; init; }
    public required IReadOnlyList<long> ContactIds { get; init; }
    /// <summary>One of: no_more_leads, wallet_empty.</summary>
    public string? StoppedBecause { get; init; }
}

/// <summary>In the body, so an address never sits in a web log.</summary>
public sealed record RecordQuestion
{
    /// <summary>The street address, with any unit: 100 Sample St</summary>
    public required string Address { get; init; }
    /// <summary>Its five digit ZIP code</summary>
    public required string Zip { get; init; }
}

public sealed record Reminder
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required DateTimeOffset RemindAt { get; init; }
    /// <summary>One of: one_time, daily, weekly, monthly, yearly.</summary>
    public required string Repeats { get; init; }
    public required bool Completed { get; init; }
    public long? ContactId { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record ReminderCreate
{
    public required string Title { get; init; }
    /// <summary>With an offset: 2027-02-03T09:00:00-06:00</summary>
    public required DateTimeOffset RemindAt { get; init; }
    public string? Description { get; init; }
    public long? ContactId { get; init; }
    /// <summary>One of: one_time, daily, weekly, monthly, yearly.</summary>
    public string? Repeats { get; init; }
    /// <summary>Email the agent too, not only the Hub's bell</summary>
    public bool? Email { get; init; }
}

public sealed record ReminderPage : IPage<Reminder>
{
    public required IReadOnlyList<Reminder> Data { get; init; }
    public string? NextCursor { get; init; }
}

/// <summary>Send only what changes.</summary>
public sealed record ReminderUpdate : Patch
{
    public string? Title { get; init; }
    public DateTimeOffset? RemindAt { get; init; }
    public string? Description { get; init; }
    public bool? Completed { get; init; }
}

public sealed record Repairs
{
    /// <summary>To make it like new</summary>
    public long? FullCents { get; init; }
    /// <summary>To make it ready to rent</summary>
    public long? RentReadyCents { get; init; }
    /// <summary>One of: estimate, sent.</summary>
    public required string Basis { get; init; }
}

public sealed record Stage
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required bool IsWon { get; init; }
    public required bool IsLost { get; init; }
}

public sealed record CrmTask
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    /// <summary>One of: pending, in_progress, completed.</summary>
    public required string Status { get; init; }
    /// <summary>One of: low, medium, high, urgent.</summary>
    public required string Priority { get; init; }
    public DateOnly? DueDate { get; init; }
    public string? DueTime { get; init; }
    public long? ContactId { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}

public sealed record TaskCreate
{
    public string? Description { get; init; }
    public DateOnly? DueDate { get; init; }
    /// <summary>24 hour, Central: 14:30</summary>
    public string? DueTime { get; init; }
    /// <summary>One of: low, medium, high, urgent.</summary>
    public string? Priority { get; init; }
    public required string Title { get; init; }
    public long? ContactId { get; init; }
}

public sealed record TaskPage : IPage<CrmTask>
{
    public required IReadOnlyList<CrmTask> Data { get; init; }
    public string? NextCursor { get; init; }
}

/// <summary>Send only what changes.</summary>
public sealed record TaskUpdate : Patch
{
    public string? Description { get; init; }
    public DateOnly? DueDate { get; init; }
    /// <summary>24 hour, Central: 14:30</summary>
    public string? DueTime { get; init; }
    /// <summary>One of: low, medium, high, urgent.</summary>
    public string? Priority { get; init; }
    public string? Title { get; init; }
    /// <summary>true finishes it, false reopens it</summary>
    public bool? Completed { get; init; }
}

public sealed record Transaction
{
    public required long Id { get; init; }
    public string? Address { get; init; }
    /// <summary>One of: sale, lease, referral, retainer, other.</summary>
    public required string Kind { get; init; }
    /// <summary>One of: open, closed.</summary>
    public required string Status { get; init; }
    public DateOnly? ClosedOn { get; init; }
    /// <summary>Another agent's file that this agent is also on</summary>
    public required bool Shared { get; init; }
}

public sealed record TransactionPage : IPage<Transaction>
{
    public required IReadOnlyList<Transaction> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed record Webhook
{
    public required long Id { get; init; }
    public required string Url { get; init; }
    public required IReadOnlyList<string> Events { get; init; }
    /// <summary>One of: active, disabled.</summary>
    public required string Status { get; init; }
    public DateTimeOffset? FailingSince { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record WebhookCreate
{
    /// <summary>An https:// address of yours</summary>
    public required string Url { get; init; }
    /// <summary>Any of: contact.created, contact.updated, contact.deleted, task.created, task.updated, task.completed, task.deleted, deal.created, deal.updated, deal.deleted, appointment.created, appointment.updated</summary>
    public required IReadOnlyList<string> Events { get; init; }
}

public sealed record WebhookList : IPage<Webhook>
{
    public required IReadOnlyList<Webhook> Data { get; init; }
    public string? NextCursor { get; init; }
}

public sealed class AccountApi
{
    private readonly Transport _http;

    internal AccountApi(Transport http) => _http = http;

    /// <summary>Check a key: its app, its permissions and its spending.</summary>
    public Task<Me> MeAsync(CancellationToken cancel = default) =>
        _http.Send<Me>(HttpMethod.Get, "/me", null, null, cancel);

    /// <summary>Get the agent's profile. Needs `profile:read`.</summary>
    public Task<Profile> ProfileAsync(CancellationToken cancel = default) =>
        _http.Send<Profile>(HttpMethod.Get, "/profile", null, null, cancel);
}

public sealed class ContactsApi
{
    private readonly Transport _http;

    internal ContactsApi(Transport http) => _http = http;

    /// <summary>List contacts. Needs `contacts:read`.</summary>
    public Task<ContactPage> ListAsync(long? limit = null, string? cursor = null, string? email = null, string? phone = null, string? q = null, DateTimeOffset? updatedSince = null, long? groupId = null, CancellationToken cancel = default) =>
        _http.Send<ContactPage>(HttpMethod.Get, "/contacts" + Transport.Query(("limit", limit), ("cursor", cursor), ("email", email), ("phone", phone), ("q", q), ("updated_since", updatedSince), ("group_id", groupId)), null, null, cancel);

    /// <summary>List contacts, page after page. Needs `contacts:read`.</summary>
    public IAsyncEnumerable<Contact> AllAsync(long? limit = null, string? email = null, string? phone = null, string? q = null, DateTimeOffset? updatedSince = null, long? groupId = null, CancellationToken cancel = default) =>
        _http.Pages<ContactPage, Contact>(at => "/contacts" + Transport.Query(("limit", limit), ("email", email), ("phone", phone), ("q", q), ("updated_since", updatedSince), ("group_id", groupId), ("cursor", at)), cancel);

    /// <summary>Add a contact. Needs `contacts:write`.</summary>
    public Task<Contact> CreateAsync(ContactCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Contact>(HttpMethod.Post, "/contacts", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get a contact. Needs `contacts:read`.</summary>
    public Task<Contact> GetAsync(long contactId, CancellationToken cancel = default) =>
        _http.Send<Contact>(HttpMethod.Get, $"/contacts/{contactId}", null, null, cancel);

    /// <summary>Change a contact. Needs `contacts:write`.</summary>
    public Task<Contact> UpdateAsync(long contactId, ContactUpdate body, CancellationToken cancel = default) =>
        _http.Send<Contact>(HttpMethod.Patch, $"/contacts/{contactId}", body, null, cancel);

    /// <summary>Remove a contact. Needs `contacts:write`.</summary>
    public Task DeleteAsync(long contactId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/contacts/{contactId}", null, null, cancel);
}

public sealed class GroupsApi
{
    private readonly Transport _http;

    internal GroupsApi(Transport http) => _http = http;

    /// <summary>List groups. Needs `contacts:read`.</summary>
    public Task<GroupList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<GroupList>(HttpMethod.Get, "/groups", null, null, cancel);

    /// <summary>Add a group. Needs `contacts:write`.</summary>
    public Task<Group> CreateAsync(GroupCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Group>(HttpMethod.Post, "/groups", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get a group. Needs `contacts:read`.</summary>
    public Task<Group> GetAsync(long groupId, CancellationToken cancel = default) =>
        _http.Send<Group>(HttpMethod.Get, $"/groups/{groupId}", null, null, cancel);

    /// <summary>Remove a group. Its contacts stay. Needs `contacts:write`.</summary>
    public Task DeleteAsync(long groupId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/groups/{groupId}", null, null, cancel);

    /// <summary>Put contacts in a group. Needs `contacts:write`.</summary>
    public Task<Group> AddContactsAsync(long groupId, GroupAdd body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Group>(HttpMethod.Post, $"/groups/{groupId}/contacts", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Take a contact out of a group. Needs `contacts:write`.</summary>
    public Task RemoveContactAsync(long groupId, long contactId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/groups/{groupId}/contacts/{contactId}", null, null, cancel);
}

public sealed class NotesApi
{
    private readonly Transport _http;

    internal NotesApi(Transport http) => _http = http;

    /// <summary>List a contact's notes. Needs `notes:read`.</summary>
    public Task<NoteList> ListAsync(long contactId, CancellationToken cancel = default) =>
        _http.Send<NoteList>(HttpMethod.Get, $"/contacts/{contactId}/notes", null, null, cancel);

    /// <summary>Add a note to a contact. Needs `notes:write`.</summary>
    public Task<Note> CreateAsync(long contactId, NoteCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Note>(HttpMethod.Post, $"/contacts/{contactId}/notes", body, idempotencyKey ?? Transport.NewKey(), cancel);
}

public sealed class TasksApi
{
    private readonly Transport _http;

    internal TasksApi(Transport http) => _http = http;

    /// <summary>List tasks. Needs `tasks:read`.</summary>
    public Task<TaskPage> ListAsync(long? limit = null, string? cursor = null, string? status = null, long? contactId = null, DateOnly? dueBefore = null, CancellationToken cancel = default) =>
        _http.Send<TaskPage>(HttpMethod.Get, "/tasks" + Transport.Query(("limit", limit), ("cursor", cursor), ("status", status), ("contact_id", contactId), ("due_before", dueBefore)), null, null, cancel);

    /// <summary>List tasks, page after page. Needs `tasks:read`.</summary>
    public IAsyncEnumerable<CrmTask> AllAsync(long? limit = null, string? status = null, long? contactId = null, DateOnly? dueBefore = null, CancellationToken cancel = default) =>
        _http.Pages<TaskPage, CrmTask>(at => "/tasks" + Transport.Query(("limit", limit), ("status", status), ("contact_id", contactId), ("due_before", dueBefore), ("cursor", at)), cancel);

    /// <summary>Add a task. Needs `tasks:write`.</summary>
    public Task<CrmTask> CreateAsync(TaskCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<CrmTask>(HttpMethod.Post, "/tasks", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get a task. Needs `tasks:read`.</summary>
    public Task<CrmTask> GetAsync(long taskId, CancellationToken cancel = default) =>
        _http.Send<CrmTask>(HttpMethod.Get, $"/tasks/{taskId}", null, null, cancel);

    /// <summary>Change, finish or reopen a task. Needs `tasks:write`.</summary>
    public Task<CrmTask> UpdateAsync(long taskId, TaskUpdate body, CancellationToken cancel = default) =>
        _http.Send<CrmTask>(HttpMethod.Patch, $"/tasks/{taskId}", body, null, cancel);

    /// <summary>Remove a task. Needs `tasks:write`.</summary>
    public Task DeleteAsync(long taskId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/tasks/{taskId}", null, null, cancel);
}

public sealed class RemindersApi
{
    private readonly Transport _http;

    internal RemindersApi(Transport http) => _http = http;

    /// <summary>List reminders. Needs `reminders:read`.</summary>
    public Task<ReminderPage> ListAsync(long? limit = null, string? cursor = null, bool? completed = null, CancellationToken cancel = default) =>
        _http.Send<ReminderPage>(HttpMethod.Get, "/reminders" + Transport.Query(("limit", limit), ("cursor", cursor), ("completed", completed)), null, null, cancel);

    /// <summary>List reminders, page after page. Needs `reminders:read`.</summary>
    public IAsyncEnumerable<Reminder> AllAsync(long? limit = null, bool? completed = null, CancellationToken cancel = default) =>
        _http.Pages<ReminderPage, Reminder>(at => "/reminders" + Transport.Query(("limit", limit), ("completed", completed), ("cursor", at)), cancel);

    /// <summary>Add a reminder. Needs `reminders:write`.</summary>
    public Task<Reminder> CreateAsync(ReminderCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Reminder>(HttpMethod.Post, "/reminders", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get a reminder. Needs `reminders:read`.</summary>
    public Task<Reminder> GetAsync(long reminderId, CancellationToken cancel = default) =>
        _http.Send<Reminder>(HttpMethod.Get, $"/reminders/{reminderId}", null, null, cancel);

    /// <summary>Change, finish or reopen a reminder. Needs `reminders:write`.</summary>
    public Task<Reminder> UpdateAsync(long reminderId, ReminderUpdate body, CancellationToken cancel = default) =>
        _http.Send<Reminder>(HttpMethod.Patch, $"/reminders/{reminderId}", body, null, cancel);

    /// <summary>Remove a reminder. Needs `reminders:write`.</summary>
    public Task DeleteAsync(long reminderId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/reminders/{reminderId}", null, null, cancel);
}

public sealed class PipelinesApi
{
    private readonly Transport _http;

    internal PipelinesApi(Transport http) => _http = http;

    /// <summary>List pipelines and their stages. Needs `deals:read`.</summary>
    public Task<PipelineList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<PipelineList>(HttpMethod.Get, "/pipelines", null, null, cancel);
}

public sealed class DealsApi
{
    private readonly Transport _http;

    internal DealsApi(Transport http) => _http = http;

    /// <summary>List deals. Needs `deals:read`.</summary>
    public Task<DealPage> ListAsync(long? limit = null, string? cursor = null, long? pipelineId = null, long? contactId = null, bool? archived = null, CancellationToken cancel = default) =>
        _http.Send<DealPage>(HttpMethod.Get, "/deals" + Transport.Query(("limit", limit), ("cursor", cursor), ("pipeline_id", pipelineId), ("contact_id", contactId), ("archived", archived)), null, null, cancel);

    /// <summary>List deals, page after page. Needs `deals:read`.</summary>
    public IAsyncEnumerable<Deal> AllAsync(long? limit = null, long? pipelineId = null, long? contactId = null, bool? archived = null, CancellationToken cancel = default) =>
        _http.Pages<DealPage, Deal>(at => "/deals" + Transport.Query(("limit", limit), ("pipeline_id", pipelineId), ("contact_id", contactId), ("archived", archived), ("cursor", at)), cancel);

    /// <summary>Add a deal. Needs `deals:write`.</summary>
    public Task<Deal> CreateAsync(DealCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Deal>(HttpMethod.Post, "/deals", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get a deal. Needs `deals:read`.</summary>
    public Task<Deal> GetAsync(long dealId, CancellationToken cancel = default) =>
        _http.Send<Deal>(HttpMethod.Get, $"/deals/{dealId}", null, null, cancel);

    /// <summary>Change or move a deal. Needs `deals:write`.</summary>
    public Task<Deal> UpdateAsync(long dealId, DealUpdate body, CancellationToken cancel = default) =>
        _http.Send<Deal>(HttpMethod.Patch, $"/deals/{dealId}", body, null, cancel);

    /// <summary>Remove a deal. Needs `deals:write`.</summary>
    public Task DeleteAsync(long dealId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/deals/{dealId}", null, null, cancel);
}

public sealed class AppointmentsApi
{
    private readonly Transport _http;

    internal AppointmentsApi(Transport http) => _http = http;

    /// <summary>List appointments. Needs `appointments:read`.</summary>
    public Task<AppointmentPage> ListAsync(long? limit = null, string? cursor = null, long? contactId = null, string? status = null, DateTimeOffset? startsAfter = null, CancellationToken cancel = default) =>
        _http.Send<AppointmentPage>(HttpMethod.Get, "/appointments" + Transport.Query(("limit", limit), ("cursor", cursor), ("contact_id", contactId), ("status", status), ("starts_after", startsAfter)), null, null, cancel);

    /// <summary>List appointments, page after page. Needs `appointments:read`.</summary>
    public IAsyncEnumerable<Appointment> AllAsync(long? limit = null, long? contactId = null, string? status = null, DateTimeOffset? startsAfter = null, CancellationToken cancel = default) =>
        _http.Pages<AppointmentPage, Appointment>(at => "/appointments" + Transport.Query(("limit", limit), ("contact_id", contactId), ("status", status), ("starts_after", startsAfter), ("cursor", at)), cancel);

    /// <summary>Book an appointment. Needs `appointments:write`.</summary>
    public Task<Appointment> CreateAsync(AppointmentCreate body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Appointment>(HttpMethod.Post, "/appointments", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Get an appointment. Needs `appointments:read`.</summary>
    public Task<Appointment> GetAsync(long appointmentId, CancellationToken cancel = default) =>
        _http.Send<Appointment>(HttpMethod.Get, $"/appointments/{appointmentId}", null, null, cancel);

    /// <summary>Move an appointment to another time. Needs `appointments:write`.</summary>
    public Task<Appointment> MoveAsync(long appointmentId, AppointmentMove body, CancellationToken cancel = default) =>
        _http.Send<Appointment>(HttpMethod.Patch, $"/appointments/{appointmentId}", body, null, cancel);

    /// <summary>Cancel an appointment. Needs `appointments:write`.</summary>
    public Task<Appointment> CancelAsync(long appointmentId, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Appointment>(HttpMethod.Post, $"/appointments/{appointmentId}/cancel", null, idempotencyKey ?? Transport.NewKey(), cancel);
}

public sealed class CampaignsApi
{
    private readonly Transport _http;

    internal CampaignsApi(Transport http) => _http = http;

    /// <summary>List campaigns. Needs `campaigns:read`.</summary>
    public Task<CampaignList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<CampaignList>(HttpMethod.Get, "/campaigns", null, null, cancel);

    /// <summary>List who is in a campaign. Needs `campaigns:read`.</summary>
    public Task<CampaignContactPage> ListContactsAsync(long campaignId, long? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _http.Send<CampaignContactPage>(HttpMethod.Get, $"/campaigns/{campaignId}/contacts" + Transport.Query(("limit", limit), ("cursor", cursor)), null, null, cancel);

    /// <summary>List who is in a campaign, page after page. Needs `campaigns:read`.</summary>
    public IAsyncEnumerable<CampaignContact> ListContactsAllAsync(long campaignId, long? limit = null, CancellationToken cancel = default) =>
        _http.Pages<CampaignContactPage, CampaignContact>(at => $"/campaigns/{campaignId}/contacts" + Transport.Query(("limit", limit), ("cursor", at)), cancel);

    /// <summary>Put a contact in a campaign. Needs `campaigns:write`.</summary>
    public Task<CampaignContact> AddContactAsync(long campaignId, CampaignAdd body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<CampaignContact>(HttpMethod.Post, $"/campaigns/{campaignId}/contacts", body, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>Stop a campaign for a contact. Needs `campaigns:write`.</summary>
    public Task StopContactAsync(long campaignId, long contactId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/campaigns/{campaignId}/contacts/{contactId}", null, null, cancel);
}

public sealed class ListsApi
{
    private readonly Transport _http;

    internal ListsApi(Transport http) => _http = http;

    /// <summary>List lead lists. Needs `lists:read`.</summary>
    public Task<LeadListPage> ListAsync(CancellationToken cancel = default) =>
        _http.Send<LeadListPage>(HttpMethod.Get, "/lists", null, null, cancel);

    /// <summary>List who is on a lead list. Needs `lists:read`.</summary>
    public Task<ContactPage> ListContactsAsync(long listId, long? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _http.Send<ContactPage>(HttpMethod.Get, $"/lists/{listId}/contacts" + Transport.Query(("limit", limit), ("cursor", cursor)), null, null, cancel);

    /// <summary>List who is on a lead list, page after page. Needs `lists:read`.</summary>
    public IAsyncEnumerable<Contact> ListContactsAllAsync(long listId, long? limit = null, CancellationToken cancel = default) =>
        _http.Pages<ContactPage, Contact>(at => $"/lists/{listId}/contacts" + Transport.Query(("limit", limit), ("cursor", at)), cancel);

    /// <summary>Buy more leads for a list, from the agent's wallet. Needs `leads:buy`.</summary>
    public Task<Purchase> BuyAsync(long listId, BuyLeads body, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Purchase>(HttpMethod.Post, $"/lists/{listId}/buy", body, idempotencyKey ?? Transport.NewKey(), cancel);
}

public sealed class HomesApi
{
    private readonly Transport _http;

    internal HomesApi(Transport http) => _http = http;

    /// <summary>Analyze a deal. Needs `analysis:read`.</summary>
    public Task<DealAnalysis> AnalyzeDealAsync(DealQuestion body, CancellationToken cancel = default) =>
        _http.Send<DealAnalysis>(HttpMethod.Post, "/deal-analysis", body, null, cancel);

    /// <summary>Look up a county property record. Needs `property:read`.</summary>
    public Task<PropertyRecord> GetPropertyRecordAsync(RecordQuestion body, CancellationToken cancel = default) =>
        _http.Send<PropertyRecord>(HttpMethod.Post, "/property-record", body, null, cancel);
}

public sealed class TransactionsApi
{
    private readonly Transport _http;

    internal TransactionsApi(Transport http) => _http = http;

    /// <summary>List the agent's own transactions. Needs `transactions:read`.</summary>
    public Task<TransactionPage> ListAsync(string? status = null, long? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _http.Send<TransactionPage>(HttpMethod.Get, "/transactions" + Transport.Query(("status", status), ("limit", limit), ("cursor", cursor)), null, null, cancel);

    /// <summary>List the agent's own transactions, page after page. Needs `transactions:read`.</summary>
    public IAsyncEnumerable<Transaction> AllAsync(string? status = null, long? limit = null, CancellationToken cancel = default) =>
        _http.Pages<TransactionPage, Transaction>(at => "/transactions" + Transport.Query(("status", status), ("limit", limit), ("cursor", at)), cancel);
}

public sealed class EventsApi
{
    private readonly Transport _http;

    internal EventsApi(Transport http) => _http = http;

    /// <summary>List upcoming Hub events. Needs `events:read`.</summary>
    public Task<EventList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<EventList>(HttpMethod.Get, "/events", null, null, cancel);
}

public sealed class ClassesApi
{
    private readonly Transport _http;

    internal ClassesApi(Transport http) => _http = http;

    /// <summary>List upcoming CE classes. Needs `classes:read`.</summary>
    public Task<CeClassList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<CeClassList>(HttpMethod.Get, "/classes", null, null, cancel);
}

public sealed class WebhooksApi
{
    private readonly Transport _http;

    internal WebhooksApi(Transport http) => _http = http;

    /// <summary>List webhooks. Needs `webhooks:manage`.</summary>
    public Task<WebhookList> ListAsync(CancellationToken cancel = default) =>
        _http.Send<WebhookList>(HttpMethod.Get, "/webhooks", null, null, cancel);

    /// <summary>Add a webhook. Needs `webhooks:manage`.</summary>
    public Task<NewWebhook> CreateAsync(WebhookCreate body, CancellationToken cancel = default) =>
        _http.Send<NewWebhook>(HttpMethod.Post, "/webhooks", body, null, cancel);

    /// <summary>Remove a webhook. Needs `webhooks:manage`.</summary>
    public Task DeleteAsync(long webhookId, CancellationToken cancel = default) =>
        _http.Send(HttpMethod.Delete, $"/webhooks/{webhookId}", null, null, cancel);

    /// <summary>Turn a webhook back on. Needs `webhooks:manage`.</summary>
    public Task<Webhook> EnableAsync(long webhookId, CancellationToken cancel = default) =>
        _http.Send<Webhook>(HttpMethod.Post, $"/webhooks/{webhookId}/enable", null, null, cancel);

    /// <summary>Send a test notice. Needs `webhooks:manage`.</summary>
    public Task<Ping> TestAsync(long webhookId, string? idempotencyKey = null, CancellationToken cancel = default) =>
        _http.Send<Ping>(HttpMethod.Post, $"/webhooks/{webhookId}/test", null, idempotencyKey ?? Transport.NewKey(), cancel);

    /// <summary>See what was sent and what you answered. Needs `webhooks:manage`.</summary>
    public Task<DeliveryPage> DeliveriesAsync(long webhookId, long? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _http.Send<DeliveryPage>(HttpMethod.Get, $"/webhooks/{webhookId}/deliveries" + Transport.Query(("limit", limit), ("cursor", cursor)), null, null, cancel);

    /// <summary>See what was sent and what you answered, page after page. Needs `webhooks:manage`.</summary>
    public IAsyncEnumerable<Delivery> DeliveriesAllAsync(long webhookId, long? limit = null, CancellationToken cancel = default) =>
        _http.Pages<DeliveryPage, Delivery>(at => $"/webhooks/{webhookId}/deliveries" + Transport.Query(("limit", limit), ("cursor", at)), cancel);
}

/// <summary>One agent's Hub. Make a key at theblacksheephub.com/developers.</summary>
public sealed class BlackSheepHub
{
    public BlackSheepHub(string apiKey, HubOptions? options = null)
    {
        var http = new Transport(apiKey, options);
        Account = new(http);
        Contacts = new(http);
        Groups = new(http);
        Notes = new(http);
        Tasks = new(http);
        Reminders = new(http);
        Pipelines = new(http);
        Deals = new(http);
        Appointments = new(http);
        Campaigns = new(http);
        Lists = new(http);
        Homes = new(http);
        Transactions = new(http);
        Events = new(http);
        Classes = new(http);
        Webhooks = new(http);
    }

    public AccountApi Account { get; }
    public ContactsApi Contacts { get; }
    public GroupsApi Groups { get; }
    public NotesApi Notes { get; }
    public TasksApi Tasks { get; }
    public RemindersApi Reminders { get; }
    public PipelinesApi Pipelines { get; }
    public DealsApi Deals { get; }
    public AppointmentsApi Appointments { get; }
    public CampaignsApi Campaigns { get; }
    public ListsApi Lists { get; }
    public HomesApi Homes { get; }
    public TransactionsApi Transactions { get; }
    public EventsApi Events { get; }
    public ClassesApi Classes { get; }
    public WebhooksApi Webhooks { get; }
}
