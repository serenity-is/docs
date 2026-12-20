# Dialog Addons

A feature often needs to add something to the dialogs of entities it doesn't own: a History tab, a link to a dashboard of
the record, a button that opens a related page. Dialog addons let it do so without a change in the dialogs: the server
says which addons a dialog has for the user, and the client adds them as tabs, toolbar buttons or menu items.

<video alt="The History tab of an order, with all the changes, then only the ones of a field" controls preload="metadata" poster="../startsharp/features/img/audit-log-history-poster.webp">
  <source src="../startsharp/features/img/audit-log-history.mp4" type="video/mp4" />
</video>

## Turning Them On

In the script init of the application, e.g. `Modules/Common/script-init/dialogaddons-init.ts` of StartSharp:

```ts
import { DialogAddons } from "@serenity-is/corelib";
import { serverDialogAddonSource } from "@serenity-is/extensions";
import { AuditHistoryView } from "@serenity-is/pro.extensions";

// the addons come from the IDialogAddonProvider's of the server
DialogAddons.addSource(serverDialogAddonSource);

// the component of the History tab
AuditHistoryView.register();

DialogAddons.enableAutoRegister(args => {
    // args.cancel = true leaves an addon out of a dialog, e.g. args.addon.Key === "History"
});
```

From then on, every entity dialog asks the sources for the addons of its entity type once per page: the key of its row,
e.g. `Northwind.Order`, else its own entity type.

## Giving Addons on the Server

To show a dashboard in a dialog, you don't need a provider of your own: StartSharp Enterprise has one that is
[set on the dashboard](../startsharp/features/dashboards.md#dashboards-in-dialogs), or with a `[DashboardLink]` attribute on the row.

An `IDialogAddonProvider` gives the addons of an entity type that the user may see:

```cs
public class CustomerDashboardAddonProvider : IDialogAddonProvider
{
    public IEnumerable<DialogAddon> GetAddons(string entityType, IRequestContext context)
    {
        if (entityType != "Northwind.Customer" || !context.Permissions.HasPermission("Northwind:General"))
            yield break;

        yield return new DialogAddon
        {
            Key = "SalesDashboard",
            Placement = DialogAddonPlacements.Button,
            Title = "Sales",
            Icon = "fa fa-bar-chart",
            Url = "~/Dashboards/customer-sales?f.Customer={CustomerID}",
            Target = "_blank"
        };
    }
}

services.TryAddEnumerable(ServiceDescriptor.Singleton<IDialogAddonProvider, CustomerDashboardAddonProvider>());
```

The `Services/Extensions/DialogAddon/List` service of Serenity.Extensions collects them from all the providers, keeping
the first one of a key, and sorts them by their `Order`. Only the permitted ones should be given, as the client shows what it gets.

A `DialogAddon` has:

| Property | |
|---|---|
| `Key` | Unique in a dialog, e.g. `History`; the key of its tab. |
| `Placement` | `tab` (the default), `button`, or `menu` (`DialogAddonPlacements`). |
| `Title`, `Icon`, `Hint` | What it shows; the title may be a local text key. |
| `Order` | Its order among the others. |
| `Component` | The key of the client component that a tab shows, or that a button opens in a dialog. |
| `Url`, `Target` | The address that a button or menu item opens instead of a component. |
| `VisibleOnTab` | The tab of the form that a button or menu item is shown on only. |
| `ShowForNew` | Whether it is shown for a new record too; false by default. |
| `Options` | The options of the component. |

A tab is added after the tabs of the form, or after the ones of the template when the dialog has a `Tabs` element, like the
customer dialog of the Northwind sample. In a dialog without tabs, it is a button that opens it in a dialog. Menu
addons are items of the toolbar's actions menu, not a separate `.s-dialog-addon-menu`. The toolbar creates addon
buttons and items, which can be hidden by their action, e.g. `toolbar.setActionHidden("addon:SalesDashboard", true)`.
With a header toolbar, a tab addon in a dialog without tabs is also an actions-menu item.

### Placeholders

The `Url` and the text `Options` may have placeholders of the fields of the record, e.g. `{CustomerID}`, which are
filled from the record as it is being edited, URL-encoded in an address. An addon whose placeholder has no value, e.g. as
no customer is chosen yet, is hidden until it has one.

## Components

A tab, or a button without an address, shows a component that the client registers by the key the addon gives:

```ts
DialogAddons.registerComponent("MyApp.CustomerNotes", (host, context) => {
    const view = new CustomerNotesView(host, context.entityId, context.options);
    return {
        update: context => view.load(context.entityId),   // another record was loaded
        destroy: () => view.destroy()                     // the dialog was closed
    };
});
```

The context has the dialog, the addon, the entity type, the ID and the record of the dialog, and the options of the addon
with their placeholders filled. The dialog is null on a page without one (see below). A tab creates its component when it is shown first.

A tab component can call `context.setCount(count)` to show a count by its title; null or zero removes it. To show a
count before the tab is opened, pass a third argument to `registerComponent`:

```ts
DialogAddons.registerComponent("MyApp.Attachments", (host, context) => new AttachmentsView(host, context), {
    count: async context => (await AttachmentService.Count({ EntityId: context.entityId })).Count
});
```

The `count` callback runs for each record until the component is created; the component then sets its own count.
Counts are cleared on record changes. If a reload fails, the previous count for the same record stays; new records have
none by default. A component can also implement
`hasUnsavedChanges(): boolean` to tell the dialog's [unsaved changes guard](entitydialog.md#unsaved-changes-guard)
about independently saved work such as a draft. It is checked even in view mode and on save-close.

`DialogAddons.addSource` also takes a function of your own, e.g. for addons that don't need the server:

```ts
DialogAddons.addSource(entityType => entityType === "Northwind.Order" ?
    [{ Key: "Print", Placement: "menu", Title: "Print", Url: "~/Northwind/OrderPrint/{OrderID}" }] : []);
```

## Addons on Other Pages

The [User Management page](../startsharp/features/user-management-page.md) and the Roles page show the addons of their rows
without a dialog. Your own pages can fetch and place tab components for a record:

```ts
for (const addon of await DialogAddons.getAddons("Northwind.Order")) {
    if ((addon.Placement || "tab").toLowerCase() !== "tab" || !DialogAddons.supportsPages(addon))
        continue;
    const context = DialogAddons.createContext(addon, { entityType: "Northwind.Order", entityId: order.OrderID, entity: order });
    const component = DialogAddons.createComponent(addTab(DialogAddons.getTitle(addon)), context);
    // retain the component and call update or destroy when the record changes or the page closes
}
```

Only the components that can do without a dialog are shown on such pages. Tell it as you register one:

```ts
DialogAddons.registerComponent("MyApp.Attachments", (host, context) => new AttachmentsView(host, context), { pages: true });
```

The components of the Notes and History tabs have it. `DialogAddons.supportsPages(addon)` checks that a component is
registered and supports pages. A component with `pages: true` should check `context.dialog` before it uses it.

`getCount(context)` gives the count before a component is created. It returns `null` when there is no count and
`undefined` when the callback fails, so a page can keep the previous count on failure. Pass a `setCount` callback to
`createContext` for the component to update its count.

For button and menu addons, `open(context)` opens the URL or component. URL addons do not need a registered component.
A page places these actions itself. The handler passed to `enableAutoRegister` applies to dialogs, not pages.

## The Building Blocks

The addons are built on hooks that other features can use too:

- `BaseDialog.onAfterInit`, static and per dialog, is raised when a dialog is initialized, with its form, tabs and
  toolbar there, and `EntityDialog.onAfterLoadEntity` when it loads a record.
- `addPropertyTab(container, { key, title, paneId })` adds a tab to the tabs of a property grid and returns its pane, and
  `activePropertyTabKey(container)` gives the key of the active one.
- `TabsExtensions.addTab(tabs, { key, title, paneId })` does the same for the tabs in the template of a dialog.

## See Also

- [Audit Log](../startsharp/features/data-audit-log.md), whose History tab is an addon
- [Dashboards in Dialogs](../startsharp/features/dashboards.md#dashboards-in-dialogs)
- [Entity Links](../framework/entity-links.md)
- [EntityDialog and CRUD Workflows](entitydialog.md)
