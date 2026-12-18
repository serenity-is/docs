# Telling the Technician

The bell told Maria that she was mentioned. It should also tell her when she gets a work order. This time you publish the notification
yourself.

## The Type of the Notification

A notification has a type, which is a class that writes its text. It also has data, for what the text needs.

Create a `Notifications` folder in `Modules/Maintenance/WorkOrder`, and `WorkOrderAssignedData.cs` in it:

<a id="work-order-assigned-data-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

public class WorkOrderAssignedData
{
    public int WorkOrderId { get; set; }
}
```

Then `WorkOrderAssignedNotification.cs`:

<a id="work-order-assigned-notification-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

public class WorkOrderAssignedNotification : NotificationType<WorkOrderAssignedData>
{
    public const string TypeKey = "Maintenance.WorkOrderAssigned";

    public override string Key => TypeKey;
    public override string Title => "Work orders assigned to you";
    public override string Icon => "fa fa-wrench";

    public override NotificationChannelMode GetChannelMode(string channel) => NotificationChannelMode.On;

    protected override NotificationContent Render(NotificationMessage message, WorkOrderAssignedData data,
        IRequestContext context)
    {
        return new(NotificationText.Format("{0} assigned {1} to you", message.ActorName, message.EntityTitle));
    }
}
```

- The text is written when a user reads it, not when it is published, so it has the current title of the work order. That is why the data
  has the ID, and not the title.
- `GetChannelMode` turns on the email too, which is off for a new type by default. Users can change both in their own settings.

Register it in `Initialization/Startup.cs`, below the line that adds the notifications:

```csharp
services.AddNotifications();
services.AddNotificationType<Maintenance.WorkOrderAssignedNotification>();
```

<video alt="The type of a notification, with its data and its text" controls preload="metadata" poster="img/08-telling-the-technician/08a-a-notification-of-your-own-poster.webp" data-scene="img/08-telling-the-technician/08a-a-notification-of-your-own.scene.json">
  <source src="img/08-telling-the-technician/08a-a-notification-of-your-own.mp4" type="video/mp4" />
</video>

## Publishing It

The save handler knows when a work order gets another technician. Replace the content of `WorkOrderSaveHandler.cs`:

<a id="work-order-save-handler-08-snippet"></a>
```csharp
using MyRow = MaintenanceTutorial.Maintenance.WorkOrderRow;

namespace MaintenanceTutorial.Maintenance.RequestHandlers;

[GenerateInterface]
public class WorkOrderSaveHandler(IRequestContext context, INotificationPublisher notifications) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IWorkOrderSaveHandler
{
    protected override async Task SetInternalFieldsAsync(CancellationToken cancellationToken = default)
    {
        await base.SetInternalFieldsAsync(cancellationToken);

        // the status is not in the request when only other fields are changed
        if (!Row.IsAssigned(MyRow.Fields.Status) || Row.Status == Old?.Status)
            return;

        Row.CompletedDate = Row.Status == WorkOrderStatus.Completed ? DateTime.Today : null;
    }

    protected override async Task AfterSaveAsync(CancellationToken cancellationToken = default)
    {
        await base.AfterSaveAsync(cancellationToken);

        if (!Row.IsAssigned(MyRow.Fields.AssignedUserId) ||
            Row.AssignedUserId == null ||
            Row.AssignedUserId == Old?.AssignedUserId)
            return;

        notifications.Publish(UnitOfWork, new Notification(WorkOrderAssignedNotification.TypeKey,
            new WorkOrderAssignedData { WorkOrderId = Row.WorkOrderId!.Value })
        {
            UserIds = [Row.AssignedUserId.Value.ToInvariant()],
            ActorUserId = User.GetIdentifier(),
            EntityType = MyRow.Fields.RowIdentifier,
            EntityId = Row.WorkOrderId.Value.ToInvariant()
        });
    }
}
```

`AfterSaveAsync` runs after the record is written, when a new work order has its ID. The method compares the technician with the
old one, so that changing the due date doesn't notify anyone.

The notification is published with the unit of work of the save. If the save is rolled back, nobody hears of it.

As the bulk update of chapter 5 calls this handler, it notifies the technicians too, without another line of code.

## The Address in the Emails

An email is sent when a notification is not read in 10 minutes. It has a link to the work order, but the emails are written in the
background, where the address of the site is not known. Add it to `appsettings.Development.json`, with the address that your application
runs at:

```json
"EnvironmentSettings": {
  "SiteExternalUrl": "http://localhost:5000"
}
```

<video alt="Publishing the notification when a work order gets another technician" controls preload="metadata" poster="img/08-telling-the-technician/08b-publishing-it-poster.webp" data-scene="img/08-telling-the-technician/08b-publishing-it.scene.json">
  <source src="img/08-telling-the-technician/08b-publishing-it.mp4" type="video/mp4" />
</video>

Your server needs its own address in its own settings.

## Trying It

Build and run the application. Assign *Monthly test run* to Kevin, and impersonate him, or sign in as him in another browser. After a
moment, the bell shows the notification:

> **admin** assigned **Monthly test run** to you

<video alt="Assigning a work order, and the notification of the technician" controls preload="metadata" poster="img/08-telling-the-technician/08c-what-kevin-sees-poster.webp" data-scene="img/08-telling-the-technician/08c-what-kevin-sees.scene.json">
  <source src="img/08-telling-the-technician/08c-what-kevin-sees.mp4" type="video/mp4" />
</video>

You don't get a notification for what you do yourself, so assigning a work order to your own user shows nothing.

Kevin can choose what he gets in **Notification settings**, on his *My Account* page.
[Notifications](../../startsharp/features/notifications.md) has the settings for the whole application.

Next: [The History of a Work Order](09-history-of-a-work-order.md).
