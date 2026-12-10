# Unreleased

These notes collect the changes since 10.13.0 until the next release.

Two problems found right after 10.13.0 are fixed:

- **The attendees of a meeting.** Opening a meeting showed errors, and the type and status of its attendees were empty
  (StartSharp).
- **Server typings that changed from build to build.** A generated file could import a client type from a file that
  only re-exports it, and which file it picked could change with each build.

There are also new features:

- **A subtitle under the title of a grid.** `DataGrid.setSubtitle` shows a line under the title, e.g. the counts of the
  records, which the order grid of Northwind Pro uses.
- **Panes that scroll together.** With the experimental `bodyScroller` option of SleekGrid, the pinned columns of a grid
  no longer trail the other columns while it is scrolled. The StartSharp template turns it on.
- **The title of a report PDF.** The PDF of an HTML report has the title of the report, instead of the URL of its page.
- **Replacing the icons of the framework.** The icons with a shared purpose are in `commonIcons`, so an application
  replaces one everywhere at once, e.g. to use another icon set.
- **Previous and next record in dialogs.** A dialog opened from a grid steps through the records of the grid.
- **Sort, checkboxes and actions in card views.** The cards of a grid have what its table has.
- **Notes on records.** A Notes tab for the dialogs, with replies, reactions and mentions.
- **Toolbar buttons that are not needed.** A grid can hide the refresh and column picker buttons of its toolbar while its
  pager and the header menu offer the same, and hides the column picker while it shows cards. A toolbar hides and
  disables its buttons by their action, so the ones that do it don't undo each other.

And one more fix:

- **Frozen rows that were not seen.** The rows frozen with `frozenRows` or `frozenBottom` had no height until the grid
  was resized.

## The Attendees of a Meeting

Opening a meeting showed *The enum type "Meeting.MeetingAttendeeType" was not found* errors, and the Attendee Type and
Attendance Status columns of its attendee list were empty. Since 10.7.0 the keys of these enums are inferred from the
module, i.e. `Pro.Meeting.MeetingAttendeeType`, but the columns still named the old keys in their
`EnumSelectFormatter` attributes.

The columns set the formatter with the enum type now, so they follow the key of the enum:

```cs
[EnumSelectFormatter(typeof(MeetingAttendeeType), AllowClear = false)]
public MeetingAttendeeType AttendeeType { get; set; }
```

`EnumSelectFormatterAttribute` has this new constructor for an enum or a `StringEnum` type, like `EnumEditorAttribute`,
so the key does not have to be written by hand. The formatter also uses the text keys and texts that the members of the
enum declare, e.g. with a `DescriptionText` attribute, as the enum editor does, instead of always
`Enums.<EnumKey>.<Member>` (Serenity.Extensions).

### Upgrading

Updating the packages is enough. An application that has its own `EnumSelectFormatter` attributes with a hand-written
`EnumKey` may switch to the type constructor, which also avoids this kind of mismatch when an enum gets an inferred key.

## Server Typings That Changed From Build to Build

When one TypeScript file re-exports a type of another, e.g. a page that has
`export { CustomerCardView } from "./CustomerCardView"`, both files list that type. The type lister scanned the files in
parallel and kept the order in which they finished, and the generator took the first type it found for a registration
key. So a generated server typings file, e.g. the columns of a grid with a card view, could import the type from the
file that re-exports it, and that could change from one build to the next, leaving a modified file and, if the
re-export does not include that type, a broken build.

The type lister has a fixed order now:

- **By path, index files last.** The files are ordered by their path, and the index files (`index.ts`, `index.tsx`,
  `index.d.ts`...) come after the others, as they usually re-export the types of the others.
- **The declaring file first.** A type that a file declares comes before the same type that another file re-exports,
  so the generated code imports it from the file that declares it.

This applies to both `sergen` and the builds that generate the server typings (Pro.Coder).

### Upgrading

Updating the packages is enough. If a build of 10.13.0 or earlier changed the imports of a generated file in the
`ServerTypes` folder of an application, the next build should change them back.

## A Subtitle Under the Title of a Grid

A grid can show a short subtitle under its title, e.g. the counts of its records:

```ts
protected override onViewProcessData(response: ListResponse<OrderRow>) {
    response = super.onViewProcessData(response);
    this.setSubtitle(stringFormat("{0} orders.", response.TotalCount));
    return response;
}
```

The subtitle is a `div.subtitle-text` inside the title element (`div.grid-title`), after the text of the title, so it goes
where the title goes, e.g. the header of the page with `pageHeaderPlacement`. It is text or an element, and null or an
empty string removes it. It is kept when the title changes, and a grid without a title shows it once it gets one. The
themes show it in the secondary color, in the font of the body, under the title.

`pageHeaderPlacement` puts the `heading` role on the text of the title (`div.title-text`) now, instead of the whole
title element, so a screen reader does not read the subtitle as a part of the heading.

The order grid of Northwind Pro uses it for *84 orders. 15 not shipped, 5 past the required date.* The counts are of
all the orders the filters match, not only those of the page, so they come from the server: the grid lists the orders
with the new list service of `ProOrderEndpoint`, which also counts the orders that are not shipped and the late ones,
with the same filters, when the request has `IncludeStatusCounts`. A count that is zero is left out (StartSharp).

### Upgrading

Updating the packages is enough. CSS or tests that look for `role="heading"` on the `div.grid-title` in the header of a
page should look for it on its `div.title-text`.

## Panes That Scroll Together

A grid with pinned columns has a pane for them and one for the others, and each used to scroll on its own: the browser
scrolled the pane under the pointer, and a script moved the others to the same place a frame later, so the pinned
columns trailed the others while scrolling. With the new `bodyScroller` option of SleekGrid, the body panes are inside
one element that scrolls them vertically, so the browser moves them together:

```ts
import { gridDefaults } from "@serenity-is/sleekgrid";

gridDefaults.bodyScroller = true;
```

It is experimental and off by default in SleekGrid. The StartSharp template turns it on for all the grids with the line
above in `Modules/Common/script-init/sleekgrid-init.ts`. Remove the line, or set it to `false`, if a grid misbehaves
with it, and please report what you see. It can also be set for one grid in its options, and is read when the grid is
created.

What changes in the grid:

- **One vertical scroller.** The body panes are inside a `div.sg-body-scroller`, which has the vertical scrollbar, at
  the far end of the grid, after the columns pinned to the end, so `endPaneScrollbar` does not apply. The panes are as
  tall as their rows, and `getScrollContainerY()` returns the scroller.
- **One horizontal scrollbar.** The main pane scrolls only horizontally, and its own scrollbar is hidden, as that would
  be under its last row. A scrollbar under the scroller, `div.sg-hbar`, as wide as the main pane, scrolls it, and the
  headers move with it with no delay. It is in a new `hscroll` row of the grid areas of the container, above the rows
  frozen at the bottom, where the scrollbar of the main pane was.
- **The wheel over the pinned columns.** Turned sideways, or with shift, it scrolls the main pane, as before.
- **Scrollbars that take no room.** On touch devices, and on macOS by default, the scrollbars are drawn over the
  content. The horizontal one is then drawn over the end of the scroller while the main pane is scrolled, by touch or
  the trackpad.
- **Classes.** The container has the `sg-body-scroll` class, and `sg-hscroll` while the horizontal scrollbar is shown.

It was checked with pinned columns at the start and the end, rows frozen at the top and the bottom, 50,000 rows and
keyboard navigation, in the new *Frozen Rows and Columns* sample under *Advanced Samples / SleekGrid* (StartSharp),
which has options for all of them. It was not checked with `autoHeight` or a right to left page yet.

### Upgrading

An application created before this version gets it by adding the line above to its `sleekgrid-init.ts`. CSS that
selects a body pane as a child of the container, e.g. `.slick-container > .slick-viewport.sg-body`, should also match
it inside the scroller, `.slick-container > .sg-body-scroller > .slick-viewport.sg-body`.

## The Title of a Report PDF

A PDF viewer shows the title of a document, e.g. on its tab or toolbar. The PDF of an HTML report had the URL of the
page it was made from there, as its page had no `<title>`, and a browser uses the URL then. With the in-process
requests of the Puppeteer converter that was `in-process.invalid/Serenity.Extensions/Report/Render?key=...`, which read
like an error.

The PDF now gets the title of the report in the registry, e.g. the one from its `[DisplayName]` attribute, when the
page has no title of its own:

```cs
[Report("Northwind.SalesByCategory")]
[DisplayName("Sales by Category")]
[ReportDesign(MVC.Views.Reports.SalesByCategory)]
public class SalesByCategoryReport : IReport
```

A `<title>` in the view of the report comes first, and can have values of its data, as the order detail report of
Northwind does now:

```html
<title>Invoice #IX@(Model.Order!.OrderID)</title>
```

A report can also set it in code, with the new `DefaultTitle` option of the converter:

```cs
public void Customize(IHtmlToPdfOptions options)
{
    options.DefaultTitle = "Invoice " + OrderID;
}
```

A report that has neither, i.e. no `<title>` and no display name, still gets the URL. The origin of the in-process
requests in it is `report.internal` now, instead of `in-process.invalid`. Its requests are run in memory as before and
are never sent. The title of a structured report was already the one of its print page.

Only the Puppeteer converter uses `DefaultTitle`, the WKHtmlToPdf one does not.

### Upgrading

Updating the packages is enough. A class that derives from `HtmlReportPdfRenderer` can pass the `IReportRegistry` to
its new optional constructor parameter, without which there is no default title. Code that compares a URL with the
text `in-process.invalid` should use `InProcessRequestPipeline.IsInProcessUrl` or `InProcessRequestPipeline.Origin`.

## Toolbar Buttons That Are Not Needed

Some buttons of the toolbar of a grid repeat what is already in the grid. The pager has a reload button, so the refresh
button of the toolbar does the same. The header menu of the columns opens the column picker, so does the column picker
button. Two settings hide them, both off by default:

```ts
import { DataGrid } from "@serenity-is/corelib";
import { HeaderMenuPlugin } from "@serenity-is/pro.extensions";

DataGrid.defaultOptions.hideRefreshWithPager = true;
HeaderMenuPlugin.defaultOptions.hideColumnPickerButton = true;
```

The StartSharp template sets them in a new file, `Modules/Common/script-init/toolbar-init.ts`.

- `hideRefreshWithPager` hides the refresh button of a grid that uses a pager. It is also an option of a grid, so one
  grid can keep its button, and a grid whose pager has no reload button (`showReload: false`) keeps it as well.
- `hideColumnPickerButton` is an option of the header menu plugin. The button is hidden while the header of the grid is
  shown and a column has the header menu button, and it comes back while all the columns are hidden, as there is no
  header to open the menu from then.

One case needs no setting. The column picker button can't be used while a grid shows cards instead of its columns, so
the card view always hides it then, and shows it again with the table.

### Hiding and Disabling Toolbar Buttons by Their Action

These are built on two new methods of `Toolbar`, which are for any toolbar, e.g. the one of a dialog:

```ts
// in an updateInterface override
this.toolbar.setActionHidden(CommonActionKeys.Clone, !this.isEditMode());
this.toolbar.setActionDisabled(CommonActionKeys.SaveAndClose, !this.canSave());

// a feature names its reason
toolbar.setActionHidden(CommonActionKeys.ColumnPicker, true, "card-view");
```

`CommonActionKeys` has the actions of the buttons the framework creates, like `Add`, `Refresh`, `ColumnPicker`,
`SaveAndClose`, `ApplyChanges`, `Delete` and `Clone`, so they are not typed as strings in many places. The action of
a button is still a string, so an application uses its own for its buttons, e.g. `"export-pdf"`.

They address the buttons by their `action`, and replace code that finds a button and toggles it. The difference is that
the ones that hide a button don't undo each other:

- Without a reason, the call replaces the `visible` (or `disabled`) of the buttons. `true` hides them, `false` shows
  them even if their own `visible` is false, like the clone button of a dialog, and `null` leaves it to their `visible`
  again.
- With a reason, `true` hides the buttons for that reason and `false` stops hiding them for it. A feature passes its
  name, so what it hides is undone on its own.
- A button is shown while its `visible`, or what replaced it, allows it, and its action is not hidden for any reason.

So when the card view stops hiding the column picker button, it stays hidden if the header menu still hides it, and
a dialog that shows its clone button does not lose that when the toolbar updates its buttons. The calls apply at once,
to the buttons created later and to the ones placed outside the toolbar with `buttonElement` as well.
`isActionHidden` and `isActionDisabled` tell what is set for an action.

Code that toggles a button directly keeps working as before; it just does not combine with the others. The dialogs
and samples of the framework that found a button by its class to toggle it use the methods now, and the buttons of
`ReportDialog` have actions for it: `print-preview`, `run`, `export-pdf`, `export-xlsx` and `export-csv`.

A group of a grid toolbar with no button to show takes no room now, and a grid toolbar with nothing to show is not shown
at all.

While doing this, a problem of SleekGrid was fixed: `onBeforeHeaderCellDestroy` was not raised for the header cell of a
column that was hidden, and could be raised with another column for the other cells.

### Upgrading

Updating the packages is enough, and nothing changes in an existing application, except that the column picker button is
hidden while a grid shows cards. To hide the refresh and column picker buttons, add the `toolbar-init.ts` file with the
lines above to `Modules/Common/script-init`, and import it in `script-init/index.ts`.

## Replacing the Icons of the Framework

The icons of the framework were Font Awesome classes written in each widget and page, so using another icon, or another
icon set, meant overriding the methods that create them. The ones with a shared purpose are in one object now:

```ts
import { commonIcons, faIcon } from "@serenity-is/corelib";

commonIcons.refresh = "sv-refresh";
commonIcons.delete = faIcon("trash-o");
```

They are read when something renders, so setting them in the script initialization of the application, e.g. in a file
under `Modules/Common/script-init`, changes the icon everywhere it is used: the buttons of the grids and dialogs, and the
pages of Pro.Extensions like the translations, languages, audit log, email queue and exception log pages. A grid or dialog
can still set the `icon` of one of its buttons itself.

The keys name the purpose and not the icon, and follow `CommonActionKeys` where the icon is of an action:

- Grid and dialog buttons: `add`, `refresh`, `columnPicker`, `editFilter`, `saveAndClose`, `applyChanges`, `delete`,
  `editMode`, `clone`
- The title bar of a dialog: `close`, `maximize`, `restoreWindow`
- Actions of pages: `search`, `save`, `edit`, `clear`, `copy`, `undo`, `download`, `upload`, `print`, `previous`,
  `next`, `externalLink`, `localization`, `restoreDefaults`
- Menus of actions: `moreActions` (horizontal dots, the actions menu of a toolbar), `rowActions` (horizontal dots, of a
  row or record) and `cardActions` (vertical dots, of a card or dialog)
- States and notes: `success`, `warning`, `info`
- Others: `dragHandle`, `expand`, `collapse`

A value is the CSS classes of the icon without a color. A toolbar button has the color as its `iconColor`, e.g. the new
record button of a grid is `icon: commonIcons.add, iconColor: "green"`, and other widgets add theirs with
`iconWithColor(icon, color)`. An icon that is set with a color class of its own keeps it:

```ts
commonIcons.add = "sv-plus text-primary"; // not green in the grids any more
```

The icons of the toolbar of the HTML content editor are in `htmlEditorIcons`. A package adds the icons of its own
purposes to `commonIcons` by declaration merging:

```ts
declare module "@serenity-is/corelib" {
    interface CommonIcons { pin: string; }
}

commonIcons.pin ??= faIcon("thumb-tack");
```

The defaults are the icons that were used before, with one exception: deleting is `fa-trash` everywhere now, where the
delete button of the dialogs had `fa-trash-o`; set `commonIcons.delete = faIcon("trash-o")` for that one. The icons that only one page
uses, e.g. the ones of the statuses of an email, are still in the code of the pages.

## Toolbar Buttons of a Kind

A toolbar button was a plain button with a colored icon. Giving it Bootstrap button classes in its `cssClass`, e.g.
`btn btn-danger`, did not look right, as the theme styles and the color of the icon were still those of a plain button.
A button has a `kind` for that now:

```ts
{ title: "Approve", action: "approve", icon: faIcon("check"), kind: "primary", onClick: ... },
{ title: "Reject", action: "reject", icon: commonIcons.close, kind: "outline-danger", onClick: ... }
```

The kind is one of the theme colors (`primary`, `secondary`, `success`, `danger`, ...), one of them with an `outline-`
prefix, `outline`, or `link`. The icon of such a button has the color of its text.

The color of the icon of a plain button is a property of its own, `iconColor`, and not a class in the icon:

```ts
{ title: "Import", icon: commonIcons.upload, iconColor: "blue", onClick: ... }
```

It is left out when the button has a kind. The buttons of the framework have their colors this way now, so a dialog can
make its delete button `kind: "danger"` without a red icon on a red button. A color class in an `icon`, e.g.
`faIcon("plus", "green")`, still works for a plain button.

## Menu and Split Buttons, and the Actions Menu of a Toolbar

A toolbar button with `items` is a menu, and one with `type: "split"` is a button with an arrow that opens its items:

```ts
{
    title: "Export", icon: commonIcons.download, items: [
        { title: "Excel", action: "export-xlsx", onClick: ... },
        { title: "PDF", action: "export-pdf", onClick: ... }
    ]
},
{
    title: "Save", kind: "primary", type: "split", onClick: ..., items: [
        { title: "Save & new", onClick: ... },
        { title: "Save as copy", separator: true, onClick: ... }
    ]
}
```

The items are tool buttons themselves: they have an icon, action, `visible`, `disabled` and hotkey, and
`setActionHidden` and `setActionDisabled` of the toolbar apply to them by their action. An item of the `danger` kind is
red and comes after a divider, like one with a `separator`. A menu none of whose items is shown is hidden.

A toolbar also has an actions menu for the buttons that don't need a place of their own. A button goes into it with
`inActionsMenu`, always, or while the toolbar is narrower than a width:

```ts
{ title: "Clone", action: CommonActionKeys.Clone, inActionsMenu: true, onClick: ... },
{ title: "Delete", action: CommonActionKeys.Delete, kind: "danger", inActionsMenu: true, onClick: ... },
// below 768px, or a number of pixels
{ title: "Print", action: "print", inActionsMenu: "md", onClick: ... }
```

The width is the one of the toolbar and not of the window, as a dialog or a panel can be narrow on a wide screen. The
menu button comes at the end of the toolbar, and is there only while it has an item to show. The `inActionsMenu` option
of a toolbar tells it for all its buttons without changing them, and `actionsMenuButton` changes the menu button,
whose icon is `commonIcons.moreActions`:

```ts
new Toolbar({
    buttons,
    inActionsMenu: tb => tb.action === CommonActionKeys.Delete ? true : undefined,
    actionsMenuButton: { icon: commonIcons.cardActions }
});
```

`findButton` returns the item of a button that is only in the menu, so code that toggles a button by its class still
works. The "Toolbar Buttons" page under UI Elements of the advanced samples shows all of these.

## Toggle Buttons and Switches in Toolbars

A toolbar button can be a toggle button, which stays pressed until it is clicked again, or a switch:

```ts
// keeps its state itself, starting as pressed
{ title: "Bold", icon: faIcon("bold"), type: "toggle", action: "bold", pressed: true, onToggle: value => ... },
// shows the state of the page, which onToggle changes
{ title: "Cards", type: "toggle", pressed: () => this.cards, onToggle: value => this.cards = value },
{ title: "Show deleted", type: "switch", action: "deleted", onToggle: value => ... }
```

With a value in `pressed`, or `checked` for a switch, the button keeps its state itself. With a function, it shows the
state of the application: the function is called when the button is created, clicked, and when the toolbar updates its
interface. `onToggle` is called with the new state. `toolbar.isActionPressed("bold")` and
`toolbar.setActionPressed("bold", false)` read and set the state by the action of the button.

In a menu, a toggle button or a switch is an item with a check mark, also when it is in the actions menu, where the
button and its item share one state.

The two toggles the framework had are toggle buttons now:

- The "include deleted" toggle of a grid is a button of its toolbar, with the `CommonActionKeys.IncludeDeleted` action,
  so `toolbar.setActionHidden(CommonActionKeys.IncludeDeleted, true)` hides it, and it can go into the actions menu. It
  still has the `s-IncludeDeletedToggle` class, and the `pressed` class while it is on, and the saved settings of the
  grids restore it as before. Two things differ for code and styles that reach into it: it has no link (`a`) inside,
  and it is in the last button group of the toolbar, not its first element. `GridUtils.addIncludeDeletedToggle` still
  adds the older one for the grids that call it themselves.
- The localization button of a dialog looks pressed while the translations are shown.

## Dialogs with a Header and a Footer

The dialogs of StartSharp place their buttons like a modal with a header and a footer, and look the same when they open as
a panel, which is the default:

- The save button, as the primary button, and a new cancel button are in the footer.
- The toolbar with the other buttons is in the title bar, next to the title.
- The delete button is the last, red item of the actions menu (`...`) of that toolbar.

![The order dialog of Northwind Pro with its title, status and buttons in the header, a side pane, and the save button in the footer](img/unreleased/order-dialog.png)

The picture is the extended order dialog of the Northwind Pro sample, which uses most of what these notes tell about
dialogs: the title with a badge and a subtitle, a button and the previous and next record buttons in the title bar,
the tabs with their counts, a side pane, the key hint and the split save button in the footer.

The header and the footer stay in view: in a modal and in the panel of a full height page the form scrolls between them,
and in a page that scrolls itself they are sticky, so the save button does not have to be scrolled to.

It is turned on in `entitydialog-init.ts` of the template, and a dialog can keep its toolbar above its form by overriding
`useButtonPlacement`:

```ts
EntityDialog.defaultOptions.buttonPlacement = true;
```

A button of your own goes into the footer with `placement: "footer"`, in any dialog, with or without the option; the
others stay in the toolbar, wherever it is. The styles of the placement are in the Pro themes.

### Dialog Titles with Elements and a Subtitle

The title of a dialog can be an element, e.g. a text with a status badge after it, and a dialog can have a subtitle on
a line under its title, like a grid does. An entity dialog returns them from `getEntityTitle` and the new
`getEntitySubtitle`, and both follow the record as `updateTitle` is called:

```tsx
protected override getEntityTitle() {
    if (!this.isEditMode())
        return super.getEntityTitle();
    return <span>Order {this.entity.OrderID} <span class="badge">Shipped</span></span> as HTMLElement;
}

protected override getEntitySubtitle() {
    return this.entity.CustomerCompanyName;
}
```

Other dialogs can assign an element to `dialogTitle` and call `setSubtitle`; `Dialog` has a `subtitle` method and
option as well. The order dialog of the Northwind Pro sample shows "Order 11063", the code of its customer and its
status this way, with the customer and the employee under it.

The name property of the Northwind `OrderRow` is `OrderID` instead of `CustomerID`, so its dialog and the audit log show
the number of an order rather than the code of its customer.

Icon-only tool buttons are squares with a smaller icon and no border, and outline tool buttons have the background of
a card rather than none.

The header of a modal has no background band or line under it, like the title of a panel, and its footer has a line
over it instead, except in message dialogs.

Modals have a backdrop that dims and blurs the page under them. It is turned on in the new `dialog-init.ts` of the
template (`Dialog.defaults.backdrop = "static"`, so a click outside does not close a dialog), and a theme can change
it with `--s-modal-backdrop-bg` and `--s-modal-backdrop-filter`. A modal that opens over another one is raised above
it with its backdrop.

## Segmented Controls

A segmented control is a row of joined buttons one of which is on, like the filter of a list by a status with the number
of records of each, or the switch of the views of a page. It is a group of radio buttons, so the arrow keys move between
its items. There are three forms of it, which look the same:

In a toolbar, it is a button of the `segmented` type whose `items` are its segments:

```ts
{
    type: "segmented", action: "status", hint: "Status", value: "all", onChange: value => this.filterBy(value),
    items: [
        { value: "all", title: "All", count: () => this.counts.all },
        { value: "on", title: "On", count: () => this.counts.on },
        { value: "failed", title: "Failed", count: () => this.counts.failed, countColor: "danger" }
    ]
}
```

A segment has a `value`, a title, an icon or both, and can have a `count` in a badge, whose `countColor` is a neutral
one unless it is given, e.g. `danger` or `success`. A count that is a function is read again when the toolbar updates
its interface. Like the `pressed` of a toggle button, `value` is a value for a control that keeps what is chosen itself,
or a function for the state of the application. `toolbar.getActionValue("status")` and `setActionValue` read and set it.
With `inActionsMenu`, it is a group of items in the actions menu, one for each segment, with a check mark on the one
that is on.

In a form, it is the `RadioButtonEditor` with its new `Segmented` option. The value is the same; it suits a few options
with short texts, as they are side by side:

```cs
[RadioButtonEditor(typeof(Priority), Segmented = true)]
public Priority? Priority { get; set; }
```

In a page, it is the `Segmented` component, which moved from PageKit to `@serenity-is/corelib` and got `count`,
`countColor`, `hint` and `disabled` for its items, and a `size`. The one of PageKit remains, as the small one.

## One Save Button for the Dialogs

A dialog has a Save button, and an Apply Changes button beside it that is an icon only. What the second one does, saving
without closing the dialog, was not clear to many users, and it is rarely used. Its text is "Save & Keep Open" now, in
all languages, and the two can be one split button:

```ts
EntityDialog.defaultOptions.saveSplitButton = true;
```

The main part of the button saves and closes as before. Its arrow opens:

- **Save & Keep Open**, which is the apply changes button: it has the same action (`CommonActionKeys.ApplyChanges`),
  class and hotkey, so the code that hides or disables it still works.
- **Save & New**, for a new record only, which saves and loads another new record in the same dialog. The next record
  starts with the values the dialog was opened with, e.g. the ID of the master record a detail grid passes, and not
  with what the user typed.

The StartSharp template turns it on in `Modules/Common/script-init/entitydialog-init.ts`. A dialog can keep the two
buttons apart, or have no "Save & New", e.g. when its new records need something that changes from one to the next:

```ts
protected override useSaveSplitButton() { return false; }
protected override canSaveAndNew() { return false; }
```

`GridEditorDialog` has no "Save & New", as the records of an in-memory grid are started by the grid. When all the items
are hidden the button has no arrow.

One thing to check when turning it on: with the split button, the apply changes button is an item of the save button
and not one of the buttons `getToolbarButtons` returns. Code that removes it there by its index, e.g.
`buttons.splice(buttons.findIndex(x => x.action == "apply-changes"), 1)`, removes the last button instead when it is
not found. Use `buttons.filter(...)`, or `toolbar.setActionHidden(CommonActionKeys.ApplyChanges, true)`.

## Frozen Rows That Were Not Seen

The rows frozen at the top or the bottom of a grid, with the `frozenRows` and `frozenBottom` options, were in their
panes but the panes had no height, until the grid was resized, e.g. with its window. The panes were sized before the
number of rows was known, which limits the number of frozen rows, and not again when it changed. They are sized again
now whenever the number of frozen rows changes, e.g. when the first rows arrive.

### Upgrading

Updating the packages is enough.

## Audit Log for All Entities in the Template

The StartSharp template sets `AuditLog:DataAudit:Mode` to `OptOut` in its `appsettings.json`, so the changes of every
entity that has an ID are logged, and their dialogs have the History tab, except the ones with `[DataAuditLog(false)]`
or listed under `Exclude`. The default of the framework is still `OptIn`; an existing application adds the section to
get the same.

## Notes on Records

The dialog of a record can have a **Notes** tab: a conversation of the users about the record, with replies, reactions
with emojis, mentions of users with `@`, and a small rich text editor. A note is deleted at once, with an Undo in the
message that says so. The tab shows the number of the notes, as the History tab now shows the number of its entries.

![The Notes tab of an order with notes, replies, reactions, a mention and the editor](img/unreleased/entity-notes.png)

They are described in the new [Notes on Records](../startsharp/features/entity-notes.md) page of the docs.

A row gets it with an attribute:

```cs
[EntityNotes]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow
```

or by the settings, by the row identifier or the table, with wildcards:

```json
"EntityNotes": {
  "Include": [ "Northwind.Customer", "Northwind.Product*" ],
  "Exclude": [ "Northwind.Region" ]
}
```

- **Who sees them**: the users who can read the record, as the retrieve service of its row decides, read and write its
  notes. One edits and deletes only their own. The users with `EntityNotes:ModeratePermission`,
  `Administration:Security` by default, can delete the notes of others.
- **How a record is checked**: with the default retrieve handler of its row, so its read permission and what its
  behaviors apply, e.g. the filter of a tenant, hold for the notes. A rule that only the endpoint of the row has, e.g.
  a permission on its `Retrieve` action or a check in its code, does not: for such a row, derive from
  `EntityNotesHandler`, override `AuthorizeRecord` with the same rule, and register it as `IEntityNotesHandler`.
- **Who can be mentioned**: the users that `IUserMentionService` gives. It is apart from `IUserListService`, which
  lists users for the ones who manage them: who can be mentioned is usually another set. The default,
  `DefaultUserMentionService`, gives any active user, searched with `IUserListService`. If your users should not all
  be shown to each other, e.g. with tenants or teams, register your own before `AddEntityNotes`:

  ```cs
  public class TenantMentionService(IUserListService userList, IUserRetrieveService userRetriever)
      : DefaultUserMentionService(userList, userRetriever)
  {
      public override IEnumerable<IUserDefinition> Search(UserMentionContext context, string containsText, int take) =>
          base.Search(context, containsText, 100).Where(x => SameTenant(context.RequestContext, x)).Take(take);

      // a note that is saved can name any username, so the same limit applies here
      public override IUserDefinition Find(UserMentionContext context, string username) =>
          base.Find(context, username) is { } user && SameTenant(context.RequestContext, user) ? user : null;
  }

  services.AddSingleton<IUserMentionService, TenantMentionService>();
  ```

  The context also has the type and the ID of the record, e.g. to offer only the users who can see it.
  `Mentions: false` turns the mentions off. When a note is saved, the server writes what each mention shows from
  the user it names, "@" and the display name, and a mention of a user that can't be mentioned stays as plain text, so
  a note can't show one user while it names another.
- **Deleted notes**: a deleted note that has replies stays as *This note was deleted.*, without its text and its
  author, so that the replies of others are still there; who deleted it can restore it. Without replies it is gone.
- **Unsent notes**: a note that is written but not added counts as an unsaved change of the dialog, when the
  application uses the unsaved changes guard: the dialog asks before it is closed, also after a save, or another
  record is loaded. An addon component of yours gets the same by having `hasUnsavedChanges()`, and other code with
  `dialog.addUnsavedChangesCheck(() => ...)`.
- **Where they are**: the `note_Notes`, `note_Reactions` and `note_Mentions` tables, created by a migration of
  Pro.Extensions in the `ProEntityNotes` connection, which is the `Default` one unless an application has a connection
  with that key. Deleted notes stay in the table, marked as deleted.
- **What they can have**: paragraphs, bold, italic, code, lists, quotes, links to web and mail addresses, and mentions.
  The server rewrites the HTML with an allowlist before it is saved, and the page does the same before it is shown.
- **Other settings**: `Mentions` (true), `Reactions` (the emojis to react with; none turns them off), `MaxLength`
  (20000) and `Service` (`Common/EntityNotes`).

Mentions are stored with the note, but no one is notified of them yet.

The conversation is a component of its own, `CommentThread`, which reads and writes through a source you give it, so it
can show other conversations than the notes of a record:

```tsx
new CommentThread(host, {
    source: {
        load: async () => ({ comments: await loadComments(issueId), reactions: ["👍", "🎉"] }),
        save: args => saveComment(issueId, args),
        delete: id => deleteComment(id)
    }
});
```

It offers only what the source has: without `react` there are no reactions, without `restore` no Undo, and so on.

### Upgrading

An existing application adds three things to get the Notes tab, which new StartSharp projects have:

1. `services.AddEntityNotes();` in `Startup.cs`.
2. An endpoint that delegates to `IEntityNotesHandler`: copy `Modules/Common/EntityNotes/EntityNotesEndpoint.cs` from
   the template.
3. `EntityNotesView.register();` in a script that runs at startup, next to `AuditHistoryView.register()` in
   `Modules/Common/script-init/dialogaddons-init.ts`.

Then `[EntityNotes]` on the rows that should have notes.

## Tab Counts for Dialog Addons

The tab of a dialog addon can show a count. The component sets it with `context.setCount(count)`, and the new third
argument of `DialogAddons.registerComponent` gives it while the tab is not opened yet:

```ts
DialogAddons.registerComponent("MyApp.Attachments", (host, context) => new AttachmentsView(host, context), {
    count: async context => (await AttachmentService.Count({ EntityId: context.entityId })).Count
});
```

Null or 0 removes the count. A new record has none.

## Previous and Next Record in Dialogs

A dialog that is opened from a grid has previous and next record buttons in its toolbar, with the position of its
record between them, e.g. `2 of 830`. They load the record before or after it in the grid, in the order and with the
filters of the grid, so the records of a list can be looked at one after another without closing the dialog.

![The header of the order dialog with the previous and next record buttons and "2 of 830" between them](img/unreleased/record-navigation.png)

- **Keys**: Alt+PageUp and Alt+PageDown.
- **Pages**: at the last record of a page, the next button loads the next page of the grid, and goes on from there.
- **Unsaved changes**: asked about first, when the application uses the unsaved changes guard.
- **Address**: the address of the page follows the record, so a reload opens the one that is shown.
- **Card views**: the same for a dialog opened from a card, as the cards are a view of the grid.

Nothing is needed for a dialog that an entity grid opens. To turn the buttons off:

```ts
// for all dialogs
EntityDialog.defaultOptions.recordNavigation = false;

// for one dialog
protected override useRecordNavigation() { return false; }

// for the dialogs that a grid opens
protected override getRecordNavigationSource() { return null; }
```

A dialog steps through its `navigationSource`, which is a `RecordNavigationSource`. `DataGrid` is one, and any other
list can be, e.g. a dialog that you open from a list of your own:

```ts
dialog.navigationSource = {
    // where the record is in the list, or null if it is not there
    getRecordPosition: id => {
        const index = ids.indexOf(id);
        return index < 0 ? null : { index, total: ids.length, hasPrevious: index > 0, hasNext: index < ids.length - 1 };
    },
    // the ID of the record before (-1) or after (1) it, which may be a promise
    getAdjacentRecordId: (id, direction) => ids[ids.indexOf(id) + direction]
};
```

An optional `subscribeRecordsChanged` tells the dialog that the list changed, so that it shows the position again.

The buttons are a new `stepper` type of toolbar button: a previous and a next button, which are its two `items` with
their own actions, hints and hotkeys, joined with a `text` between them. `getRecordNavigationButton` of the dialog
returns it, e.g. to change it.

## Sort, Checkboxes and Actions in Card Views

A grid with a card view (`CardViewMixin`) had less in its cards than in its table. Now the cards have the same:

![The products of Northwind as cards, with Select all, the sort menu and the Table / Cards switch in the toolbar](img/unreleased/product-cards.png)

- **Sort**: a **Sort** button is shown with the cards, as they have no column headers. Its menu lists the sortable
  columns of the grid, and an item does what a click on the header of its column does. The columns of the sort have
  buttons that reverse and remove them, and the others one that adds them to the sort. It is the new `GridSortMenu`,
  which other grids can use too. The `sortMenu` option of the mixin is `"cards"` by default; `"always"` shows it with
  the table as well, and `false` leaves it out.
- **Checkboxes**: a grid with row selection, e.g. as its columns have a `[RowSelectionColumn]`, has a checkbox on each
  card and a **Select all** in the toolbar, in sync with the ones of the table. `checkboxes: false` leaves them out.
- **Actions**: a grid with the `RowActionsMixin` has the button of the menu of the row on each card.
  `rowActions: false` leaves it out.
- **Table / Cards**: the menu of the views is a switch of two parts now. A grid with a breakpoint keeps one view for
  narrow screens and one for wide ones, and the switch sets the one of the screen it is used on, so choosing the
  table on a phone leaves the desktop as it is.

With a mouse, the checkbox and the actions button are shown for the card under the pointer, for a checked card, and
for all cards once one is checked. On a touch screen they are always shown.

![Product cards with three of them checked, the actions button on one, and the bar that tells how many are selected](img/unreleased/product-cards-checked.png)

The texts `Site.CardViewMixin.Automatic`, `AutomaticHint` and `AutoViewTitle` are removed, as the *Automatic* view is.

## Save & Next, and Ctrl+S in Dialogs

The split save button of a dialog with previous and next record buttons has a **Save & Next** item as well, which
saves the record and loads the one after it in the grid, so a list of records can be gone through without going back
to the grid. It is there while the record has one after it. If the saved record leaves the
list, e.g. as it does not match the filters any more, the one that took its place is loaded.

A dialog leaves it out with:

```ts
protected override canSaveAndNext() { return false; }
```

The dialogs can be saved with the keys that are known for it, next to the ones they had:

| Key | What it does | Also |
|---|---|---|
| Ctrl+S (Command+S on a Mac) | Saves and keeps the dialog open | Alt+A |
| Ctrl+Enter | Saves and closes the dialog | Alt+S |

The browser does not open its own save dialog for Ctrl+S while a dialog that can be saved is open. A rich text editor
that uses Ctrl+Enter itself, like the one of the notes, keeps it.

A toolbar button can have several hotkeys for this, of which the first is the one to tell users:

```ts
{ title: "Approve", action: "approve", hotkey: ["mod+shift+a", "alt+p"], onClick: () => this.approve() }
```

`mod` is Ctrl, or Command on a Mac. What the browser does for the hotkey of a button is prevented now when the hotkey
clicks the button; set `hotkeyAllowDefault: true` on a button that should let it happen as well.

A dialog with its save button in its footer tells the key of that button at the start of the footer, e.g. *Ctrl
Enter to save*. The hint follows the hotkey of the button, and is hidden while the record can't be saved. To change or
remove it:

```tsx
protected override getSaveHotkeyHint(hotkey: string) { return null; }
```

Both need the options the StartSharp template turns on in `script-init/entitydialog-init.ts`: `saveSplitButton` for
the first, `buttonPlacement` for the hint. The keys work in every entity dialog.

## Labels Over the Editors

The labels of the fields of a form can be over their editors instead of beside them, which suits a form whose fields
are in columns:

```cs
[FormScript("Northwind.Order")]
[LabelPlacement(LabelPlacements.Top)]
public class OrderForm
{
    [HalfWidth]
    public string CustomerID { get; set; }
    [HalfWidth]
    public int? EmployeeID { get; set; }
}
```

- For one form: the `LabelPlacement` attribute on the form class, or `opt.labelPlacement = "top"` in the
  `getPropertyGridOptions` of its dialog.
- For all the forms of an application: `PropertyGrid.defaultOptions.labelPlacement = "top";` in a script that runs
  at startup, e.g. in `script-init`. A form can go back with `"side"`.

It is not on by default, as a form with one full width field per row gets taller with it. The extended order dialog of
the Northwind sample (StartSharp) uses it with two to four columns.

## Enter in Message Dialogs

Enter and Space press the default button of a message dialog again. With Bootstrap modals nothing had the focus after
such a dialog opened, so only Esc worked.

- `alertDialog`, `informationDialog`, `successDialog` and `warningDialog` focus their OK button.
- `confirmDialog` focuses Yes, unless you tell it otherwise. For something that can't be undone, pass
  `defaultButton: "no"`, so that a key pressed by habit does not do it:

```ts
confirmDialog("Delete record?", () => doDelete(), { defaultButton: "no" });
```

The framework does so for its own delete, discard and reset confirmations. A dialog with custom buttons marks one with
`default: true`.

## Things to Check in Your Code

- `ToolButton.hotkey` is `string | string[]` now. Code that reads it as a string needs to take the first one of an array.
- `DialogAddonContext` has a `setCount` function. Contexts made by hand, e.g. in tests, need one.
- The Save and Apply Changes buttons take Ctrl+Enter and Ctrl+S in a dialog, and stop these keys there. A handler of
  your own for them outside the dialog does not get them while the focus is in the dialog.
- Enter now presses Yes in a `confirmDialog` that does not pass `defaultButton`. Pass `defaultButton: "no"` in your
  confirmations of what can't be undone.
