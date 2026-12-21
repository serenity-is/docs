# Global Search

The search in the header finds the pages, the records and the commands of the application in one place.
`Ctrl+K` (`Cmd+K` on a Mac) and `/` open it from anywhere in a page.

<video alt="The search box over the Orders page, with the customers and orders found for alfreds, then only the orders" controls preload="metadata" poster="img/global-search-poster.webp" data-scene="img/global-search.scene.json">
  <source src="img/global-search.mp4" type="video/mp4" />
</video>

It takes the place of the input in the sidebar, and what you type still filters the menus there, which you can click while
the search is open. All the menus are shown when none of them matches, e.g. for the number of an order.

- **Pages** are the ones in the navigation of the user.
- **Records** are the ones of the rows with `[GlobalSearch]`, e.g. orders and customers, that the user can read.
- **Commands** create a record, change the language or the theme, or do what your application adds.
- **Recent** records are shown when nothing is typed. They are the last ones the user opened.

The search box is a feature of Pro.Extensions, and new StartSharp projects have it set up.

## What Can Be Typed

| Text | |
|---|---|
| `alfreds` | Pages, commands and records with that text. |
| `#10248` | The record with that number, in any type. |
| `order: alfreds` | Only the orders. The name can be the singular or plural one, or the first three letters or more. |
| `order: #10248` | The order with that number. |
| `> dark` | Only the commands. |

<video alt="The search box with the commands, such as New Order and New Customer, and the one that changes the theme to dark" controls preload="metadata" poster="img/global-search-commands-poster.webp" data-scene="img/global-search-commands.scene.json">
  <source src="img/global-search-commands.mp4" type="video/mp4" />
</video>

The same name can be used by two modules, e.g. the customers of Northwind and of Work Log. `customer:` searches both
then, and their titles show the module, e.g. *Customers · Northwind*.

Other ways to search only one type:

- The types that have results are shown as **filters** under the box, e.g. *All*, *Orders*, *Customers*.
- On the page of a type, the box offers *Search in Orders* first. Choose it with `Tab` or a click. `Backspace` at the
  start of the input leaves the type.

`Enter` opens the selected result and `Ctrl+Enter` opens it in a new tab. If the form in the page has unsaved changes, it
asks before another record takes its place.

## Setup

An application needs three things, which the StartSharp template has:

1. `services.AddGlobalSearch();` in `Startup.cs`.
2. `GlobalSearch.enable();` in a script that runs at startup, `Modules/Common/script-init/globalsearch-init.ts` in the
   template.
3. The button with the `s-header-search` class in the header of `Views/Shared/_Sidebar.cshtml`.

The options of `enable` can turn off the shortcuts or the recent records, or use another button or input:

```ts
GlobalSearch.enable({ shortcuts: false, recent: false, trigger: "#MySearchButton" });
```

### The Header

The header was only for small screens before. With the `s-app-header` class it is also shown on wide ones, over the sidebar
and the page. It has the logo and the title of the application, the search, and the language, theme and user menus. The
sidebar under it has only the navigation and the button that collapses it. Its icon band shows the name of the current
section, e.g. Administration, unless it is the same as the title of the application.

On small screens the header also has the menu button, and the language and the theme are in the sidebar, so that there is
room for the search.

You can add something of your own, e.g. a button, to the start or the end of the header in `_Sidebar.cshtml`:

```html
<header class="navbar sticky-top s-mobile-header s-app-header">
    <div class="s-app-header-start">
        ...
    </div>
    <button type="button" class="s-header-search" ...>
    <div class="s-app-header-end">
        <a class="btn btn-sm btn-outline-secondary d-none d-xl-block" href="~/Help">Help</a>
        ...
    </div>
</header>
```

The header has the background of the icon band of the sidebar. Set `--s-app-header-bg` for another one, and
`--s-app-header-border` for the color of the line under it.

The Carbon theme and the ones based on it have a faint gradient behind the title of the page, under the header. Set
`--s-page-glow` to `none` to remove it, or to another gradient.

### The Search in the Sidebar

If you prefer to have the space of the header for the pages, the input at the top of the sidebar can open the search
instead. The box opens beside the sidebar then.

1. Remove the `s-app-header` class from the header in `_Sidebar.cshtml`, so that it is only for small screens, where the
   sidebar is hidden. Keep the button with the `s-header-search` class in it.
2. Put the logo and the title in the sidebar, in place of the `<div class="s-sidebar-band-section">` element:

```html
<div class="s-sidebar-band-branding">
    <img class="s-site-logo-img s-sidebar-band-logo" />
    <span class="s-sidebar-band-title">@siteTitle</span>
</div>
```

3. Show the user menu there too, with `user: true` in the `renderSharedActions(mobile: false, user: false)` call.
4. Add the input as the first element of `<div class="s-sidebar-pane">`, if the sidebar doesn't have it already:

```html
<div id="s-sidebar-search" class="s-sidebar-search m-3">
    <i class="fa fa-search fa-flip-horizontal s-sidebar-search-icon"></i>
    <input id="s-sidebar-search-input" type="text" class="w-100 s-sidebar-search-input">
</div>
```

5. Let both of them open the search in `globalsearch-init.ts`:

```ts
GlobalSearch.enable({ trigger: ".s-sidebar-search-input, .s-header-search" });
```

An input in the sidebar that is not in `trigger` only filters the menus, as before.

## Making Records Searchable

Add the attribute to the row:

```cs
[GlobalSearch(DisplayFields = [nameof(CustomerCompanyName), nameof(OrderDate)], ValueField = nameof(Total))]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow, INameRow
```

- The records are found by the `[QuickSearch]` fields of the row, with its list handler.
- `DisplayFields` are only **shown**, under the name of a record. For example, customers that show their city are not
  found by it, unless the city is a `[QuickSearch]` field. Only the matches in the searched fields are highlighted. Up
  to two of the quick search fields are shown if none is given.
- `ValueField` is shown at the end of the line, e.g. a total.
- `Icon` and `Page` are the ones of the page in the navigation, so they are rarely needed.
- `CanCreate = false` leaves out the *New Order* command. It is only offered to the users with the insert permission.

A record is called by its name field. If it has none, or its ID is the name, it is called by its number, e.g.
*Order #10248*, and the latest ones are first.

## How a Result Opens

A record is opened like the ones of the audit log, with its **entity link**, which has the type of its dialog and the
address of its page. A row needs no setup when it follows the conventions. For the order 11077 of `Northwind.Order`:

- The dialog that is registered as `Northwind.Order` opens in the current page, if that page has it or can load it.
- If not, the box goes to `~/Northwind/Order#edit/11077`, and that page opens the record.

`Ctrl+Enter` always opens the address, in a new tab. The *New Order* command opens `~/Northwind/Order#new`.

The page of an `EntityGrid` opens both `#edit/ID` and `#new` by itself. A page that shows its records in another way has to
do it, e.g. with the `edit` and `onNew` options of `DetailRoute`, like the *User Management* and *Roles* pages:

```ts
this.route = new DetailRoute(id => this.showRecord(id), "ticket", {
    edit: true,
    onNew: () => this.addTicket()
});
```

If the page is elsewhere, give its address:

```cs
[GlobalSearch(Page = "~/Sales/Orders")]
```

To open something else, e.g. a page that shows the record without a dialog, write an `IEntityLinkProvider`:

```cs
public class ProjectLinkProvider : IEntityLinkProvider
{
    public void Resolve(IReadOnlyList<EntityReference> references, EntityLink?[] links, IRequestContext context)
    {
        if (!context.Permissions.HasPermission("WorkLog:Employee"))
            return;

        for (var i = 0; i < references.Count; i++)
        {
            if (links[i] == null && references[i].EntityType == "WorkLog.Project")
                links[i] = new() { Url = "~/WorkLog/ProjectOverview/" + references[i].EntityId };
        }
    }
}

services.TryAddEnumerable(ServiceDescriptor.Singleton<IEntityLinkProvider, ProjectLinkProvider>());
```

The audit log uses the same links. They are not asked for a record that already has one, from the `Page` of the attribute
or from its search provider, see below. A link can also open a dialog on one of its tabs, with `DialogType`, `DialogId`
and `DialogTab`.

## Who Finds What

A user finds the records of a row only with its read permission, and with its `[NavigationPermission]` if it has one.
`[ServiceLookupPermission]` is not enough. The fields that the user can't read are not shown.

The records come from the list handler of the row, so its filters apply, e.g. the one of a tenant, and so do the ones of
its behaviors.

> A rule that only the endpoint of the row has does not apply, e.g. another permission on its `List` action, or a check
> in its code. Don't add the attribute to such a row, or move the rule to its list handler.

## Settings

The settings are in the `GlobalSearch` section:

| Setting | Default | |
|---|---|---|
| `MinLength` | `2` | The fewest characters that the records are searched with. A number is searched with one. |
| `Take` | `5` | The most records that are shown of a type. |
| `Recent` | `6` | How many recent records are shown. They are not recorded if it is `0`. |
| `TimeLimit` | `1500` | How many milliseconds a request goes on to search another type. The rest is searched with a second request. |
| `SourceTimeout` | `5000` | How many milliseconds a type can take before it is left out of the results. |
| `Sources` | | The settings of a type, see below. |

`Sources` can turn a type off, or give it a short name to type before the colon:

```json
"GlobalSearch": {
  "Sources": {
    "Northwind.Supplier": { "Enabled": false },
    "Northwind.Order": { "Alias": "o" }
  }
}
```

The settings can't make a row searchable, as its endpoint may have rules of its own, see above.

`SourceTimeout` also limits the database queries of the rows, in whole seconds, so it works for the list handlers that are
not asynchronous too. All the recent records together don't take longer than it either.

If the attribute of a row is not valid, e.g. `DisplayFields` has a list of other records, the row is not searched and the
error is in the log. The others still work.

## Adding Commands

```ts
const remove = GlobalSearch.addCommands(() => [{
    key: "docs",
    title: "Documentation",
    icon: "fa fa-book",
    keywords: "help manual",
    url: "https://serenity.is/docs"
}]);
```

The function is called each time the box opens, so it can give other commands by what the page shows. Use `run` in place
of `url` to run code. `deliberate: true` is for a command that should never be selected by itself, like *Sign Out*. Call
`remove` when a page that added commands is destroyed.

## Searching Other Records

Write an `IGlobalSearchProvider` for records that are not in a table, or that need a query of their own:

```cs
public class TicketSearchProvider(ITicketClient client) : IGlobalSearchProvider
{
    private const string Key = "Support.Ticket";

    public IEnumerable<GlobalSearchSource> GetSources(IRequestContext context)
    {
        if (context.Permissions.HasPermission("Support:Tickets"))
            yield return new() { Key = Key, Title = "Tickets", Singular = "Ticket", Module = "Support", Icon = "fa fa-ticket-alt" };
    }

    public async Task<GlobalSearchResult> SearchAsync(GlobalSearchQuery query, CancellationToken cancellationToken) =>
        new() { Items = [.. (await client.Search(query.Text, query.Take, cancellationToken)).Select(ToItem)] };

    public async Task<IReadOnlyList<GlobalSearchItem>> ResolveAsync(string source, IReadOnlyList<string> ids,
        IRequestContext context, CancellationToken cancellationToken) =>
        [.. (await client.Get(ids, cancellationToken)).Select(ToItem)];

    private static GlobalSearchItem ToItem(Ticket x) => new()
    {
        Source = Key, Id = x.Id, Title = x.Subject,
        Link = new() { Url = "~/Support/Ticket#edit/" + x.Id }
    };
}

services.AddGlobalSearchProvider<TicketSearchProvider>();
```

- `GetSources` gives the types only to the users who can search them. The others are not called for a type that the user
  doesn't get.
- `SearchAsync` finds the records. `query.ExactId` is true when a number is typed with `#`.
- `ResolveAsync` gives the recent records by their IDs. Leave out the ones that are deleted or that the user can't read.
- `Link` is what opens the record. Set it when the key is not the one of a row, as nothing opens without it.

The `ComponentSearchProvider` of the *Advanced Samples* is another example. It finds the components of the **Samples / Page Elements / Components**
page, which are in a list in the code.

If two providers give the same key, the one that is registered last is used. So your own provider can replace the search
of a row.

## Recent Records

A record is a recent one when it is opened from the search box, or when its dialog is open for two seconds. Only the
types that can be searched are recorded. The last ones are kept in the preferences of the user, with only the type and
the ID, so a record that is deleted, or that the user can't read any more, is not shown. Nothing is recorded while another
user is impersonated.

For a page that shows a record without a dialog, call `GlobalSearch.addRecent("Northwind.Order", id)`, as the User
Management page does for its users. If your users share an account, e.g. in a public demo, set `Recent` to `0`.
