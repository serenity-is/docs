# Email Queue

Sending an email in the middle of a request makes the user wait for the SMTP server, and fails the request when that
server is slow or down. Sending a bulletin to thousands of recipients that way is not possible at all. The email queue
of StartSharp stores the emails in the database instead, sends them in the background, tries again when sending fails,
and shows every email with its history on the Email Queue page (Administration / Email Queue).

![The email queue page with the delivery health and the list of the emails](img/email-queue-list.png)

## Turning It On

```cs
// Startup.cs
services.AddEmailSender();
services.AddEmailQueue();
```

```json
// appsettings.json
"SmtpSettings": {
  "Host": "smtp.example.com",
  "Port": 587,
  "From": "no-reply@example.com",
  "AutoUseQueue": true
},
"EmailQueueJob": {
  "Enabled": true,
  "Interval": 30,
  "BatchSize": 50
}
```

- `AddEmailQueue()` registers `IEmailQueue`, the `EmailQueueProcessor` that sends the queued emails, the service of the
  page, and two background jobs: *Email queue*, which sends the emails that are due, and *Email queue cleanup*, which
  removes the old ones.
- With `SmtpSettings:AutoUseQueue` on, `IEmailSender.Send` puts every email into the queue instead of sending it. The
  code that sends emails doesn't change. To send one email directly anyway, call `Send(message, skipQueue: true)`.
- The jobs need the background jobs, see [Background Jobs](background-task-system.md). In an application without them,
  keep `AutoUseQueue` off, or only the sensitive and urgent emails are sent, and the others wait for *Send now* on the
  page.
- The tables are created by the migrations of Pro.Extensions, under the `ProEmailQueue` connection key, which falls
  back to `ProExtensions`, `ProFeatures` and `Default`.

## The Page

The page starts with the health of the delivery:

- the SMTP server and its security, or the pickup folder when the emails are written to files;
- when an email was last sent;
- the failure rate of the attempts of the last 24 hours, with a chart of the failed attempts in each hour;
- the emails sent in the last 24 hours, and the average time the server took to accept one;
- how many emails wait to be sent, and since when the oldest one waits.

Its badge is *Healthy*, *Degraded* when more than a fifth of at least 10 attempts failed, *Paused*, or *Jobs off* when
the background jobs are turned off. A note tells when the application sends its emails without the queue.

The list has a tab for each state, *Queued*, *Sending*, *Sent*, *Failed* and *Cancelled*, with their counts. The search
looks in the subject, the recipients, the records the emails are about and the ID, and the filters choose a purpose and
the time the emails were queued. The *Kept* button shows only the emails that are kept, which have a bookmark icon in the
list. *Retry n failed* queues all the failed emails again, and the checked emails can be retried, cancelled, sent now, kept
or no longer kept together. *Live* refreshes the list every 10 seconds.

A click on an email opens it beside the list:

![An email sent to 14 recipients, personalized for each, with one failed delivery](img/email-queue-email.png)

- the recipients, how they were sent to, the sender, the purpose, the template, the priority, when it was queued,
  scheduled and sent, the attempts, the size and the records it is about;
- the reason it failed, from the reply of the server;
- *Preview*, the HTML at desktop or mobile width, *Plain text* and *Headers*;
- the attachments, which can be downloaded;
- *Deliveries*, the status of each recipient of an email sent individually;
- *History*, every attempt with the reply of the server and how long it took, when the email was queued, cancelled
  or queued again, and who kept it or stopped keeping it.

An email can be retried, cancelled until all of it is sent, sent now, or duplicated, which queues a copy to the same recipients.
*Keep* protects it from the [cleanup](#cleanup), until *Stop keeping*; a kept email has a *Kept* badge.

The page also has:

- *Pause queue*, which stops sending until *Resume queue*, e.g. while the SMTP server is being changed. The emails are
  still queued. Pausing turns off the schedule of the job, so the Background Jobs page shows it too.
- *Test connection*, which connects and signs in to the SMTP server without sending anything.
- *Purge sent…*, which removes the sent emails older than a number of days, but not the kept ones, nor the ones whose
  purpose keeps them longer (see [Cleanup](#cleanup)). Its dialog tells how many emails will be removed, and how many stay
  for each of these reasons, before it is confirmed.

### Who Can See It

The queue has the emails of every user, including the password reset and activation links, with which whoever reads them
can sign in as that user. So:

- The page needs the `Administration:EmailQueue` permission, which only a super admin can grant (see
  [Validating Permission Grants](../../framework/authorization.md#validating-permission-grants)).
- An email sent as *sensitive*, e.g. a password reset, an activation link or a two-factor code, has its links and its
  codes hidden on the page, which says so, and its attachments can't be downloaded there.
- The preview comes from its own address, with a content security policy that allows no scripts, in a sandboxed frame,
  so the HTML of an email can't run anything on the page.

## Sending Emails

`IEmailSender` is used as before:

```cs
emailSender.Send(subject: "Your order has shipped", body: html, mailTo: customer.Email);
```

To give the queue more to show, pass an `EmailSendOptions`:

```cs
emailSender.Send(message, new EmailSendOptions
{
    Purpose = "Invoice",
    Template = "Northwind/Invoice",
    Recipients = [new EmailRecipient(customer.Email) { DisplayName = customer.ContactName }],
    Associations = [EmailAssociation.For<OrderRow>(order.OrderID)]
});
```

| Option | What it is |
| --- | --- |
| `Purpose` | What the email is for, e.g. `Invoice`, which the page shows and filters by. It stays the same when the template is renamed. `EmailPurposes` has the ones of the framework, e.g. `PasswordReset`, `Activation`, `Invitation` and `TwoFactorCode`. |
| `Template` | The template the email was rendered from, e.g. the path of a view. |
| `Sensitive` | The email has something secret in it, so the page hides its links and codes, and it is sent right after it is queued. |
| `Recipients` | The recipients, which replace the addresses of the message. An `EmailRecipient` has the address, a display name, the ID and username of the user it is, the header it is in (`To`, `Cc` or `Bcc`), a culture, and `Values` for a personalized email. |
| `Associations` | The records the email is about, e.g. `EmailAssociation.For<OrderRow>(id)`, which uses the row identifier, `Northwind.Order`. The search of the page finds the emails of a record by its ID. |
| `DeliveryMode` | `Together`, one message to all the recipients, who see each other, or `Individually`, a copy of its own for each recipient. |
| `Personalize` | The subject and the text are templates filled for each recipient, see below. |
| `ScheduledDate` | The UTC time the queue sends the email at, instead of as soon as it can. |
| `Culture` | The culture the values of a personalized email are formatted in, for the recipients without one. |
| `Keep` | The email is kept in the queue, so neither the cleanup job nor *Purge sent* removes it. |
| `Uid` | An ID of your own, for an email that you may have to send again without knowing whether it was sent, e.g. after the server stopped. `IEmailSender` and `IEmailQueue` don't queue an email with an ID that the queue already has. |

The options also work without the queue: `EmailSender` sends each copy of an email sent individually, and ignores what
only the queue uses. The emails of the framework (account changes, password reset, activation, invitation, two-factor
code, scheduled reports, exception log notifications) set their purpose and recipients, and the ones with links or
codes are sensitive.

To queue an email without `IEmailSender`, e.g. in a transaction of your own, use `IEmailQueue.Enqueue(message, options)`,
or `EmailQueue.Enqueue(connection, message, options, userAccessor)`, which returns the ID of the email and is committed
with the connection.

### Bulletins and Personalized Emails

An email to many recipients, e.g. a bulletin or a notice to all users, is sent individually, so each recipient gets a
copy with only their own address, and a bad address doesn't affect the others. Such an email can be personalized:

```cs
emailSender.Send("Your {{ Branch }} order is ready", "<p>Dear {{ DisplayName }},</p>...", null, new EmailSendOptions
{
    Purpose = "OrderReady",
    DeliveryMode = EmailDeliveryMode.Individually,
    Personalize = true,
    Recipients = customers.Select(x => new EmailRecipient(x.Email)
    {
        DisplayName = x.ContactName,
        Culture = x.Language,
        Values = new Dictionary<string, object?> { ["Branch"] = x.City }
    }).ToList()
});
```

The subject and the text parts are [Scriban](https://github.com/scriban/scriban) templates. The values of a recipient
are its `Address`, `DisplayName`, `Username` and `UserId`, and its `Values`, which can't override those four. Numbers
and dates are formatted in the culture of the recipient, or `EmailSendOptions.Culture`, or the current one.

- The values are HTML-encoded in an HTML part, so a display name can't add markup to the email. `{{ Value | raw }}`
  writes a value as it is, so use it only for values you trust, never for what a user typed.
- A placeholder that a recipient has no value for fails the send, or the queueing, of the whole email, rather than
  sending some recipients an email with a gap.
- A template can't include other files, and its loops, recursion and output have limits.
- Text that is not part of the template, but is put into it, e.g. a product name rendered into the body by a view,
  may contain `{{`. Wrap it in `ScribanEmailTemplateRenderer.Escape(text)` so it is written as it is.
- Only an email sent individually can be personalized, as one copy can't greet everyone.

The queue stores such an email once, with its template, and fills it for each recipient when it sends that delivery.
The page shows the subject and the preview as the first recipient got them.

## How It Sends

An email is stored once, with its content and its attachments in the `mail_Messages` table, and is sent through
*deliveries*: one for an email sent together, one per recipient for an email sent individually. The job sends the
deliveries that are due every `Interval` seconds, the most urgent first, up to `BatchSize` in a run:

- A delivery is claimed with its row before it is sent, so when several servers share the database, it is sent once.
  A server that stops while sending gives it up after `LockDuration` seconds.
- A failed attempt waits `RetryDelay` seconds, and each next one twice as long, up to `MaxRetryDelay`, until
  `RetryLimit` attempts. A permanent reply of the server (`5xx`), e.g. an unknown mailbox, fails the delivery at once.
- When the mail server can't be reached, or refuses the username and password, the run ends, and it doesn't count as an
  attempt, so the emails wait until the server is back. They are given up `ServerDownLimitHours` after the first failed attempt, and
  sensitive ones, e.g. sign-in codes, after 15 minutes.
- `MaxPerMinute` stops a run when the deliveries of the last minute reach it, e.g. for the limit of a mail provider.
- A sensitive email, or one whose message has the urgent priority (`MessagePriority.Urgent`), is sent right after it is
  queued, on a background task, instead of waiting for the next run (`SendUrgentImmediately`), unless the queue is paused. A user who asked for a sign-in code doesn't wait 30 seconds.

An email is *sent* when all its deliveries are, *failed* when all failed, and *partly sent* when some of them failed.
Cancelling an email cancels its deliveries that are not sent yet, and retrying it queues its failed and cancelled
deliveries again.

| Table | What it keeps |
| --- | --- |
| `mail_Messages` | The emails: the message, the subject, the addresses, the purpose, the template, the status and the counts. |
| `mail_Deliveries` | What is sent: its status, attempts, next attempt, the reply of the server and the message ID. |
| `mail_Recipients` | The recipients of each email, with their users. |
| `mail_Associations` | The records each email is about. |
| `mail_Events` | The history: queued, sent, failed attempts, failed, cancelled, queued again, and delivery statuses. |

### Delivery Statuses

The SMTP server accepting an email doesn't mean it reached the inbox: it can bounce later, or be marked as spam. When the
mail provider tells about it, e.g. with a webhook, the application can record it by the message ID of the email:

```cs
emailQueueProcessor.RecordDeliveryStatus(messageId, EmailDeliveryStatus.HardBounce, "Mailbox does not exist");
```

The status is shown on the delivery and in the history of the email. The statuses are `Accepted`, `Delivered`,
`Deferred`, `SoftBounce`, `HardBounce` and `Complained`.

### Cleanup

*Email queue cleanup* runs every 6 hours, and removes the sent emails after `SentRetentionDays`, and the failed and
cancelled ones, also the partly sent ones, after `FailedRetentionDays`. Set either to 0 to keep those emails.

The emails of a purpose can have their own days in `Purposes`:

```json
"EmailQueueJob": {
  "SentRetentionDays": 30,
  "FailedRetentionDays": 90,
  "Purposes": {
    "TwoFactorCode": { "SentRetentionDays": 1 },
    "OrderDelivery": { "SentRetentionDays": 0, "Keep": true }
  }
}
```

| Setting of a purpose | What it is |
| --- | --- |
| `SentRetentionDays` | The days a sent email of the purpose is kept, or 0 to keep it. Without it, the one of the section is used. |
| `FailedRetentionDays` | The days a failed, cancelled or partly sent email of the purpose is kept, or 0 to keep it. Without it, the one of the section is used. |
| `Keep` | Whether the emails of the purpose are marked as kept when they are queued. The ones that were queued before are not changed. |

The case of a purpose doesn't matter. *Purge sent* leaves the emails whose purpose is kept longer than the days chosen in
its dialog, or for ever.

A kept email is never removed, whatever its status and purpose are: one with the `Keep` option or whose purpose has
`Keep` as it is queued, or one that is kept on the page. To let the cleanup remove it, use *Stop keeping* on the page.

## Settings

The `EmailQueueJob` section:

| Setting | Default | |
| --- | --- | --- |
| `Enabled` | `true` | Whether the job sends emails. |
| `Interval` | `30` | The seconds between the runs of the job, its default schedule, which can be changed on the Background Jobs page. |
| `BatchSize` | `50` | The most deliveries sent in a run. |
| `LockDuration` | `300` | The seconds a delivery is claimed for while it is sent, at least 300. |
| `RetryLimit` | `5` | The most attempts of a delivery. |
| `RetryDelay` | `60` | The seconds before the second attempt; each next one waits twice as long. |
| `MaxRetryDelay` | `3600` | The most seconds between two attempts. |
| `ServerDownLimitHours` | `72` | The hours an email waits for a mail server that can't be reached, or 0 to never give up. |
| `MaxPerMinute` | `0` | The most deliveries sent in a minute, or 0 for no limit. |
| `SentRetentionDays` | `30` | The days a sent email is kept, or 0 to keep it. |
| `FailedRetentionDays` | `90` | The days a failed or cancelled email is kept, or 0 to keep it. |
| `SendUrgentImmediately` | `true` | Whether sensitive and urgent emails are sent right after they are queued. |
| `Purposes` | | The retention of the emails of each purpose, see [Cleanup](#cleanup). |

The parts of the feature can be turned off with the feature toggles of `Serenity.Pro.EmailQueue.FeatureKeys`, e.g.
`EmailQueueJobs` to keep the jobs off on a server (see [Feature Toggles](../../framework/feature-toggles.md)).

## Upgrading From an Older Version

The migrations rename the old `Mail` table to `mail_Messages` and add the new columns and tables, and the emails that
were waiting are sent by the new job. Then:

- replace `app.UseBackgroundJob<EmailQueueJob>()` in `Startup.cs` with `services.AddEmailQueue()`;
- add the page, its script and its endpoint under `Modules/Administration/EmailQueue` from the template, and point the
  *Email Queue* link of `AdministrationNavigation.cs` to `Administration.EmailQueuePage`;
- set `SmtpSettings:AutoUseQueue` to `true` to send through the queue, and remove `EmailQueueJob:AutoUse`.

An application that already has the page, from a version before 10.12.0, needs the `Keep` and `PurgePreview` actions in its
`EmailQueueEndpoint.cs`, see the one in the template. Without them, *Keep* and the numbers of the *Purge sent* dialog fail.

See the release notes of the version for the details.

## In the Public Demo

The visitors of the public demo must not see each other's emails, so the demo keeps `AutoUseQueue` off and shows
made-up Northwind emails instead, which a sender that sends nothing "sends", and a few new ones every few minutes.
This is `services.AddEmailQueueSampleData()`, which only exists in the demo and Debug builds.
