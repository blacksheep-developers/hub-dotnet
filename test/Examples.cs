// Made by sdks/generate.py from the API description. Change that, not this.
using BlackSheep.Hub;

internal static class Examples
{
    internal static async Task Run(BlackSheepHub hub)
    {
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var contact in hub.Contacts.AllAsync())
            {
                Console.WriteLine($"{contact.Id} {contact.FirstName}");
            }
        }
        {
            var contact = await hub.Contacts.CreateAsync(new ContactCreate
            {
                FirstName = "Ana",
                LastName = "Garcia",
                Email = "ana@example.com",
            });
            Console.WriteLine($"{contact.Id} {contact.FirstName}");
        }
        {
            var contact = await hub.Contacts.GetAsync(4021);
            Console.WriteLine($"{contact.Id} {contact.FirstName}");
        }
        {
            var contact = await hub.Contacts.UpdateAsync(4021, new ContactUpdate { LastName = "Garcia" });
            Console.WriteLine($"{contact.Id} {contact.FirstName}");
        }
        {
            await hub.Contacts.DeleteAsync(4021);
        }
        {
            var contact = await hub.Contacts.MergeAsync(4021, new ContactMerge { DuplicateId = 4022 });
            Console.WriteLine($"{contact.Id} {contact.FirstName}");
        }
        {
            var page = await hub.Groups.ListAsync();
            foreach (var group in page.Data)
            {
                Console.WriteLine($"{group.Id} {group.Name}");
            }
        }
        {
            var group = await hub.Groups.CreateAsync(new GroupCreate
            {
                Name = "Spring sellers",
                Description = "Ask about the roof",
            });
            Console.WriteLine($"{group.Id} {group.Name}");
        }
        {
            var group = await hub.Groups.GetAsync(7);
            Console.WriteLine($"{group.Id} {group.Name}");
        }
        {
            await hub.Groups.DeleteAsync(7);
        }
        {
            var group = await hub.Groups.AddContactsAsync(7, new GroupAdd { ContactIds = [4021] });
            Console.WriteLine($"{group.Id} {group.Name}");
        }
        {
            await hub.Groups.RemoveContactAsync(7, 4021);
        }
        {
            var page = await hub.Notes.ListAsync(4021);
            foreach (var note in page.Data)
            {
                Console.WriteLine($"{note.Id} {note.Text}");
            }
        }
        {
            var note = await hub.Notes.CreateAsync(4021, new NoteCreate { Text = "Left a voicemail", Pinned = false });
            Console.WriteLine($"{note.Id} {note.Text}");
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var message in hub.Messages.AllAsync(4021))
            {
                Console.WriteLine($"{message.Id} {message.Text}");
            }
        }
        {
            var message = await hub.Messages.SendAsync(4021, new MessageCreate
            {
                Channel = "text",
                Text = "Is Thursday at 2 still good?",
            }, "order-1042");
            Console.WriteLine($"{message.Id} {message.Text}");
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var task in hub.Tasks.AllAsync())
            {
                Console.WriteLine($"{task.Id} {task.Title}");
            }
        }
        {
            var task = await hub.Tasks.CreateAsync(new TaskCreate
            {
                Title = "Call Ana",
                Description = "Ask about the roof",
                DueDate = DateOnly.Parse("2027-03-04"),
            });
            Console.WriteLine($"{task.Id} {task.Title}");
        }
        {
            var page = await hub.Tasks.PeopleAsync();
            foreach (var person in page.Data)
            {
                Console.WriteLine($"{person.Id} {person.Name}");
            }
        }
        {
            var task = await hub.Tasks.GetAsync(7);
            Console.WriteLine($"{task.Id} {task.Title}");
        }
        {
            var task = await hub.Tasks.UpdateAsync(7, new TaskUpdate { Description = "Ask about the roof" });
            Console.WriteLine($"{task.Id} {task.Title}");
        }
        {
            await hub.Tasks.DeleteAsync(7);
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var reminder in hub.Reminders.AllAsync())
            {
                Console.WriteLine($"{reminder.Id} {reminder.Title}");
            }
        }
        {
            var reminder = await hub.Reminders.CreateAsync(new ReminderCreate
            {
                Title = "Call Ana",
                RemindAt = DateTimeOffset.Parse("2027-03-04T14:30:00-06:00"),
                Description = "Ask about the roof",
                ContactId = 4021,
            });
            Console.WriteLine($"{reminder.Id} {reminder.Title}");
        }
        {
            var reminder = await hub.Reminders.GetAsync(7);
            Console.WriteLine($"{reminder.Id} {reminder.Title}");
        }
        {
            var reminder = await hub.Reminders.UpdateAsync(7, new ReminderUpdate { Title = "Call Ana" });
            Console.WriteLine($"{reminder.Id} {reminder.Title}");
        }
        {
            await hub.Reminders.DeleteAsync(7);
        }
        {
            var page = await hub.Pipelines.ListAsync();
            foreach (var pipeline in page.Data)
            {
                Console.WriteLine($"{pipeline.Id} {pipeline.Name}");
            }
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var deal in hub.Deals.AllAsync())
            {
                Console.WriteLine($"{deal.Id} {deal.Title}");
            }
        }
        {
            var deal = await hub.Deals.CreateAsync(new DealCreate
            {
                Title = "100 Sample St",
                Description = "Listing for Ana Garcia",
                DealType = "Listing",
            });
            Console.WriteLine($"{deal.Id} {deal.Title}");
        }
        {
            var deal = await hub.Deals.GetAsync(7);
            Console.WriteLine($"{deal.Id} {deal.Title}");
        }
        {
            var deal = await hub.Deals.UpdateAsync(7, new DealUpdate { Description = "Listing for Ana Garcia" });
            Console.WriteLine($"{deal.Id} {deal.Title}");
        }
        {
            await hub.Deals.DeleteAsync(7);
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var appointment in hub.Appointments.AllAsync())
            {
                Console.WriteLine($"{appointment.Id} {appointment.Status}");
            }
        }
        {
            var appointment = await hub.Appointments.CreateAsync(new AppointmentCreate
            {
                ContactId = 4021,
                StartsAt = DateTimeOffset.Parse("2027-03-04T14:30:00-06:00"),
                Place = "100 Sample St",
                Note = "Bring the listing packet",
            });
            Console.WriteLine($"{appointment.Id} {appointment.Status}");
        }
        {
            var appointment = await hub.Appointments.GetAsync(7);
            Console.WriteLine($"{appointment.Id} {appointment.Status}");
        }
        {
            var appointment = await hub.Appointments.MoveAsync(7, new AppointmentMove
            {
                StartsAt = DateTimeOffset.Parse("2027-03-04T14:30:00-06:00"),
            });
            Console.WriteLine($"{appointment.Id} {appointment.Status}");
        }
        {
            var appointment = await hub.Appointments.CancelAsync(7);
            Console.WriteLine($"{appointment.Id} {appointment.Status}");
        }
        {
            var page = await hub.Campaigns.ListAsync();
            foreach (var campaign in page.Data)
            {
                Console.WriteLine($"{campaign.Id} {campaign.Name}");
            }
        }
        {
            // ListContactsAllAsync reads every page. ListContactsAsync reads one.
            await foreach (var member in hub.Campaigns.ListContactsAllAsync(7))
            {
                Console.WriteLine($"{member.ContactId} {member.Status}");
            }
        }
        {
            var member = await hub.Campaigns.AddContactAsync(7, new CampaignAdd { ContactId = 4021 });
            Console.WriteLine($"{member.ContactId} {member.Status}");
        }
        {
            await hub.Campaigns.StopContactAsync(7, 4021);
        }
        {
            var page = await hub.Lists.ListAsync();
            foreach (var leadList in page.Data)
            {
                Console.WriteLine($"{leadList.Id} {leadList.Name}");
            }
        }
        {
            // ListContactsAllAsync reads every page. ListContactsAsync reads one.
            await foreach (var contact in hub.Lists.ListContactsAllAsync(7))
            {
                Console.WriteLine($"{contact.Id} {contact.FirstName}");
            }
        }
        {
            var order = await hub.Lists.BuyAsync(7, new BuyLeads { MaxLeads = 10 }, "order-1042");
            Console.WriteLine($"{order.Bought} {order.CostCents}");
        }
        {
            var analysis = await hub.Homes.AnalyzeDealAsync(new DealQuestion
            {
                Address = "100 Sample St, Austin, TX 78701",
                PriceCents = 17000000,
                ArvCents = 41000000,
            });
            Console.WriteLine($"{analysis.BestPlan} {analysis.Condition}");
        }
        {
            var record = await hub.Homes.GetPropertyRecordAsync(new RecordQuestion
            {
                Address = "100 Sample St, Austin, TX 78701",
                Zip = "78701",
            });
            Console.WriteLine($"{record.OwnerName} {record.YearBuilt}");
        }
        {
            var me = await hub.Account.MeAsync();
            Console.WriteLine($"{me.App} {me.Mode}");
        }
        {
            var profile = await hub.Account.ProfileAsync();
            Console.WriteLine($"{profile.Name} {profile.Email}");
        }
        {
            // AllAsync reads every page. ListAsync reads one.
            await foreach (var transaction in hub.Transactions.AllAsync())
            {
                Console.WriteLine($"{transaction.Id} {transaction.Status}");
            }
        }
        {
            var page = await hub.Events.ListAsync();
            foreach (var hubEvent in page.Data)
            {
                Console.WriteLine($"{hubEvent.Id} {hubEvent.Title}");
            }
        }
        {
            var page = await hub.Classes.ListAsync();
            foreach (var ceClass in page.Data)
            {
                Console.WriteLine($"{ceClass.Id} {ceClass.Name}");
            }
        }
        {
            var report = await hub.Reports.KpisAsync();
            Console.WriteLine($"{report.FromMonth} {report.ToMonth}");
        }
        {
            var page = await hub.Reports.MarketingAsync();
            foreach (var row in page.Data)
            {
                Console.WriteLine($"{row.Name} {row.ProfitCents}");
            }
        }
        {
            // MailCampaignsAllAsync reads every page. MailCampaignsAsync reads one.
            await foreach (var mailCampaign in hub.Reports.MailCampaignsAllAsync())
            {
                Console.WriteLine($"{mailCampaign.Name} {mailCampaign.Responses}");
            }
        }
        {
            var mailCampaign = await hub.Reports.MailCampaignAsync(7);
            Console.WriteLine($"{mailCampaign.Name} {mailCampaign.Responses}");
        }
        {
            var page = await hub.Webhooks.ListAsync();
            foreach (var webhook in page.Data)
            {
                Console.WriteLine($"{webhook.Id} {webhook.Status}");
            }
        }
        {
            var webhook = await hub.Webhooks.CreateAsync(new WebhookCreate
            {
                Url = "https://example.com/hub-webhook",
                Events = ["contact.created", "task.completed"],
            });
            Console.WriteLine($"{webhook.Id} {webhook.Secret}");
        }
        {
            await hub.Webhooks.DeleteAsync(7);
        }
        {
            var webhook = await hub.Webhooks.EnableAsync(7);
            Console.WriteLine($"{webhook.Id} {webhook.Status}");
        }
        {
            var ping = await hub.Webhooks.TestAsync(7);
            Console.WriteLine($"{ping.EventId}");
        }
        {
            // DeliveriesAllAsync reads every page. DeliveriesAsync reads one.
            await foreach (var delivery in hub.Webhooks.DeliveriesAllAsync(7))
            {
                Console.WriteLine($"{delivery.Event} {delivery.Status}");
            }
        }
    }
}
