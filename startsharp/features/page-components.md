# Page Components

Some pages are more than a grid: an overview with a few figures, a chart, and the details of the selected record. StartSharp has
small components for such pages, so you don't write the HTML and CSS of a card, a badge or an empty list each time.

![The customers page of the Northwind samples](../../release-notes/img/10.8.0/northwind-customers.png)

They are functions that return an element, and work in the TSX of any widget, dialog or page. They follow the theme of
the user, including the dark ones.

The **Samples / Page Elements / Components** page shows each of them with an example, and its code, which you can copy, under the code button by its title. It comes with the
*Advanced Samples* of your project. Press `Ctrl+K` anywhere and type the name of a component, e.g. `meter`, to open it. Its first tab, *Foundations*, shows the colors, tones,
corners, shadows, focus ring, motion and type of the current theme as the CSS variables to use, and the rules behind the components.

![The figures and charts of the components page](img/component-gallery.webp)

```tsx
import { Badge, Card, KeyValues, Kpi, MiniChart, Split, formatMoney, percentChange } from "@serenity-is/pro.extensions";

function CustomerOverview({ customer }: { customer: CustomerSummary }) {
    const change = percentChange(customer.revenue, customer.priorRevenue);

    return <Split side={<Card title="Contact">
        <KeyValues items={[["Name", customer.contact], ["City", customer.city]]} />
    </Card>}>
        <div class="s-tile-grid">
            <Kpi label="Revenue" value={formatMoney(customer.revenue)}
                change={change?.text} tone={change?.tone} note="last 12 months" />
            <Kpi label="Orders" value={customer.orders} />
        </div>
        <Card title="Monthly Revenue" action={<Badge tone="ok">Active</Badge>}>
            <MiniChart points={customer.months} format={v => formatMoney(v)} label="Monthly revenue" />
        </Card>
    </Split>;
}
```

## The Components

**Layout**

| Component | What it shows |
| --- | --- |
| `Card` | A card with a title, a subtitle and an action in its header, and a footer. |
| `Split` | A main column, and a narrower `side` column where there is room. |
| `Callout` | A message that stays in the page, with an icon, a title and buttons, e.g. that something is turned off. |
| `EmptyState` | An icon, a title and a hint for a list that has nothing to show, or failed to load it. |
| `LoadingState` | A placeholder while something loads, as a block, the rows of a list (`kind="list"`) or a record (`kind="record"`). |
| `Segmented` | A row of buttons, one of which is on, e.g. the view of a page. |
| `SettingRow` | A setting, with its name and what it does at the start and its control at the end. |
| `SelectableCards` | A choice whose options need more than a word, as cards with a title, a text and an icon. |
| `CodeInput` | An input for a code of a few digits, e.g. of the two-factor authentication, with a box for each. |
| `SaveBar` | A bar that stays in view at the bottom while there are unsaved changes, with *Save* and *Discard changes*. |

**Figures and charts**

| Component | What it shows |
| --- | --- |
| `Kpi` | A key figure in a tile, with how it changed, an icon and something small at its end, e.g. a sparkline. |
| `StatList` | Figures with their labels, two in a row. |
| `MiniChart` | A column or line chart with an axis and labels. |
| `MiniBars`, `Sparkline` | A small chart without axes, e.g. in a cell of a grid. |
| `BarList` | Horizontal bars, e.g. a ranking of customers. |
| `ShareBar` | The parts of a whole as one bar. |
| `Meter` | A value as a thin bar, e.g. the stock of a product, with an optional mark. |
| `Legend` | The names and colors of the series of a chart. |

**Records**

| Component | What it shows |
| --- | --- |
| `Badge` | A status in a color. |
| `StatusDot` | A dot in a color with a text, quieter than a badge, e.g. in a long list. |
| `StatusHistory` | A row of blocks in a color, one per run, hour or day, e.g. the last runs of a job or the uptime of a month. |
| `KeyValues` | Labels and values in two columns, e.g. an address, or each label over its value in a grid. |
| `ActivityFeed`, `ActivityItem` | What happened to a record, as a line of entries with a mark, who did it and when, e.g. a history. |
| `ItemList`, `ItemRow` | A short list of rows with a picture, a title, lines under it, a value and actions, e.g. the members of a role. |
| `Person` | An avatar with a name and a line under it. |
| `InitialsAvatar`, `IconAvatar` | Only the avatar, with initials or an icon. |
| `StatusTracker` | The steps a record goes through, e.g. created, shipped, delivered. |
| `ValueChange` | An old and a new value, e.g. in a preview of a change. |
| `RelativeTime` | How long ago or ahead a time is, e.g. 5 minutes ago. |
| `CopyButton` | A button that copies a text, e.g. a number or a link, and shows a check mark for a moment. |
| `Icon` | An icon that screen readers skip. |

- Components with a `tone` take `"ok"`, `"warn"`, `"danger"`, `"info"` or `"muted"`.
- A `Card` takes a `footer`, a `tone` for a stripe on its start edge (or its top one with `toneEdge="top"`), a `progress` from 0 to 100 for a
  line on its bottom edge, and `flush` for a body without padding, e.g. for a list. With `href` or `onClick`, its title is a link or a button
  that covers the card, so the whole card opens it, while the buttons and links in it still work on their own.
- A `Kpi` takes a number as its `change`, e.g. `change={3.2} changeUnit="%"`, and gives it an arrow and the tone of its sign: an increase is
  ok, unless `lowerIsBetter`. It also takes an `icon` in a tile at its start (`iconTone`), an `end`, e.g. a `Sparkline` or a `Meter`, and
  `href` or `onClick` to open something as a whole. `formatChange` gives the same text and tone for other places.
- `EmptyState` takes a `size`, `sm` for a card or `lg` for a page that has nothing yet, and a `tone` for its icon, e.g. `danger` for something
  that failed to load, which makes it an alert, or `warn` for something the user may not see. `onRetry` adds a *Retry* button, and `chart`
  puts it over faint axes in the place of a chart. `MiniChart` and `BarList` show one without values, with their `emptyText`.
- `SettingRow` makes its `title` the label of the control in it, and takes a `text`, a small `note`, an `icon`, and `stacked` for a wide control
  that goes under the texts. Rows that follow one another have a line between them. In a `Card` with `flush`, the lines reach its edges. Put
  dangerous ones last, in a card of their own with `tone="danger"`.
- `SelectableCards` takes `items` with a `value`, `title`, `text`, `icon` and `disabled`, the chosen `value` and an `onChange`. With `multiple`
  the cards are check boxes, and the value is an array. `stacked` puts them one under the other, and `cardWidth` is the least width of one.
- `CodeInput` takes the number of `digits`, 6 by default, and calls `onComplete` when the code is typed, pasted, or filled in by a phone or a
  password manager. In a form or a `PromptDialog`, use its editor, `OneTimeCodeEditor`.
- `SaveBar` has no state of its own: keep it with `ref`, and call `bar.update({ unsaved, message, saving })` when something changes. It takes
  `onSave`, or submits the form it is in without one, `onDiscard`, and `attached` for the bottom edge of a card. When it goes away, the focus
  goes back to the field it came from.
- `KeyValues` takes `[label, value]` pairs, or items with an `icon` before the label and a `hint` under the value. `layout="grid"` puts each
  label over its value, in as many columns as fit (`columnWidth`), and an item with `wide` takes a whole row.
- `StatusDot` takes `pulse` for something that runs now, and a `label` for a dot without a text, e.g. one that marks an unread item.
- `StatusHistory` takes its `items` the oldest first; each has a `tone`, a `label` for its tooltip, and an `onClick` or `href` to open what it
  stands for. `slots` keeps the number of blocks, with empty ones before the items, `size="sm"` fits a line of a list or a grid cell, and
  `legend` tells what the colors mean.
- An `ActivityItem` has an `icon` in a circle, a `media` picture, or a dot, in the color of its `tone`. Its `time` shows how long ago it was, or
  a `timeFormat` of `formatDate`, e.g. `"t"` in a feed with `groupByDay`, which puts the entries under "Today", "Yesterday" or their date.
- An `ItemRow` with an `href` is a link and one with only an `onClick` is a button; its actions stay outside of it. `selected` marks the current
  row. On the `ItemList`, `divided={false}` leaves out the lines between the rows, `hoverActions` shows the actions only under the mouse and
  `truncate` keeps each line on one line. For many rows, or rows to sort and filter, use a grid.
- Avatars take a `colorKey`, e.g. the ID of the record, so the same record has the same color everywhere.
- `Callout` has the alert colors of the theme. Set `closable` for one that the user can close, `onClose` to remember it, and `quiet` for a tip
  with only a border. For a message that comes and goes, use a toast like `notifySuccess`.
- `CopyButton` takes a `text`, or a function that returns it at the click. For a command in a menu, call `copyAndNotify(text)`, which shows a
  toast. Both also work in a site without https.
- `RelativeTime` shows the exact time as its tooltip, changes while the page is open, and shows the date when it is more than a week away. Set
  `utc` for a column that is kept in UTC, e.g. `<RelativeTime value={row.InsertDate} utc />`. Use `formatRelativeTime` for a text inside a
  sentence.
- Charts take a `label`, which screen readers read in place of the drawing. Say what the chart is about.
- For larger charts that users can change, see [Dashboards](dashboards.md).

## The Layout of a Page

These CSS classes give a page the same head and spacing as the pages of StartSharp:

| Class | Use |
| --- | --- |
| `s-page-content` | The element of the page. |
| `s-page-head`, `s-page-summary`, `s-page-actions` | The head, the line under its title, and the buttons at its end. |
| `s-page-toolbar`, `s-page-search` | A row of filters, and the search box in it. |
| `s-stack` | Parts under each other, with a space between them. |
| `s-tile-grid`, `s-card-grid` | As many tiles or cards in a row as there is room for. |

```tsx
<div class="s-page-head">
    <div>
        <h1>Categories</h1>
        <p class="s-page-summary">8 categories, 77 products</p>
    </div>
    <div class="s-page-actions">
        <button type="button" class="btn btn-sm btn-primary">New Category</button>
    </div>
</div>
```

## Showing the Details of a Record

A page that shows a record in place of its list can keep that record in the address, so the Back button returns to the list, and a
link opens the record. `DetailRoute` does that:

```ts
import { DetailRoute } from "@serenity-is/pro.extensions";

// "#view/12" shows the record 12, and null shows the list
this.route = new DetailRoute(id => id == null ? this.showList() : this.showRecord(Number(id)));
```

Call its `destroy` method when the page is destroyed. `route.current()` gives the ID that the address has when the page opens.

## Showing Records in a Calendar

`EventCalendar` shows records that have a start and an end by month, week or day, or as an agenda. The calendar of the
[Meeting module](meeting-module.md#calendar) is made with it.

![A calendar in the month view, with the small month and the groups beside it](img/meeting-calendar.png)

```tsx
import { Criteria, formatISODateTimeUTC, parseISODateTime } from "@serenity-is/corelib";
import { EventCalendar } from "@serenity-is/pro.extensions";

new EventCalendar({
    element: el => host.append(el),
    load: async (start, end) => {
        const response = await VisitService.List({
            Criteria: Criteria.and(
                Criteria(VisitRow.Fields.StartDate).lt(formatISODateTimeUTC(end)),
                Criteria(VisitRow.Fields.EndDate).gt(formatISODateTimeUTC(start)))
        });
        return response.Entities.map(x => ({
            id: x.VisitId,
            title: x.CustomerName,
            start: parseISODateTime(x.StartDate),
            end: parseISODateTime(x.EndDate),
            color: "#2563eb",
            item: x
        }));
    },
    onOpen: event => VisitDialog.open(event.id),
    onMove: (event, start, end) => VisitService.Update({
        EntityId: event.id,
        Entity: { StartDate: formatISODateTimeUTC(start), EndDate: formatISODateTimeUTC(end) }
    })
}).init();
```

| Option | Use |
| --- | --- |
| `load` | Returns the events between two dates. Include the ones that start before or end after them. |
| `onOpen` | Opens an event, from its quick view. |
| `onMove` | Saves the new time after a drag. The event goes back if it fails. Without this option, the events can't be moved. |
| `onCreate` | Adds an event, after a double click on a day or a time. |
| `groups` | The groups listed beside the calendar, which the user can hide, e.g. the types of the records. |
| `view`, `date`, `firstHour` | The view, the day and the hour it starts with. |

- An event can also have an `icon`, a line under its title (`sub`), and `details` for its quick view. Set `locked` if it can't be moved, and
  `lockedReason` to tell why.
- Call `refresh` after you save a record somewhere else, and `show(date, view)` to go to a day.
- The calendar fills its element, so give that a height.
- The first day of the week and the formats of the dates are the ones of the culture of the user.

## Grids of Rows You Already Have

`ClientGrid` is a grid whose rows you give, instead of loading them from a list service. It sorts, searches and groups them in the browser,
and has the look and the column features of the other grids.

```tsx
import { alignEndColumn, ClientGrid, ClientGridPresets, EmptyState, formatMoney } from "@serenity-is/pro.extensions";

const grid = new ClientGrid<TopProduct>({
    ...ClientGridPresets.card,
    element: host,
    idProperty: "id",
    columns: [
        { field: "name", name: "Product", width: 240 },
        { field: "revenue", name: "Revenue", width: 120, ...alignEndColumn, format: ctx => formatMoney(ctx.value) }
    ],
    items: products,
    sortBy: ["revenue DESC"],
    emptyMessage: <EmptyState title="No sales in this period" />,
    onRowClick: product => this.openProduct(product.id)
}).init();

// later, with other rows
grid.setItems(otherProducts);
```

`ClientGridPresets.card` is for a few rows in a card: as high as its rows, as wide as the card, and without a frame.
`ClientGridPresets.plain` has no lines either. Without a preset, it is a grid like the others, which scrolls.

With more than 200 rows, a grid with one of these presets also gets a fixed height and scrolls, as the page would not respond while it draws
thousands of rows. Set `maxFullRows` to change the number, or to `0` for no limit. The CSS variable `--s-client-grid-max-height` sets the height.

| Option | Description |
| --- | --- |
| `items` | The rows. |
| `columns` | The columns. |
| `columnsKey`, `propertyItems` | Takes the columns from a columns class of the server. The ones in `columns` are merged into them. |
| `columnDefaults` | What each column has unless it says otherwise, e.g. `{ width: 120 }`. |
| `idProperty` | The property that identifies a row. |
| `title`, `buttons` | The title and the toolbar buttons. |
| `quickSearch` | Adds a search box. Give a function to decide which rows match. |
| `sortBy`, `sortable` | The initial sort, and whether the columns can be sorted. |
| `grouping` | Groups the rows, e.g. `{ getter: "region" }`. |
| `footer` | Returns what the footer shows for a column, e.g. a total. |
| `responsiveColumns` | Hides columns while the grid is narrow, e.g. `{ country: 480 }`. |
| `onRowClick` | Called when a row is clicked. |
| `emptyMessage` | Shown when there are no rows. |
| `persistenceKey` | Saves the column settings of the user under this key. |
| `autoRegister` | Whether the plugins of `autoregister-init.ts` are added, `true` by default. The presets turn them off. |

`setFilter` shows only the rows a function accepts, `setGrouping` changes the groups, and `updateFooter` renders the footer again.

A cell can have more than a text, e.g. an avatar, a name and the city under it. Give the column the `richCellClass`, and return the parts from
its `format`:

```tsx
import { CellLines, CellLink, InitialsAvatar, richCellClass } from "@serenity-is/pro.extensions";

columns: [{
    field: "name", name: "Customer", width: 260, cssClass: richCellClass, format: ({ item }) => <>
        <InitialsAvatar name={item.name} colorKey={item.id} />
        <CellLines caption={item.city}>
            <CellLink onOpen={() => this.openCustomer(item.id)}>{item.name}</CellLink>
        </CellLines>
    </>
}]
```

| Helper | Use |
| --- | --- |
| `richCellClass` | The class of a column whose cells have more than a text. Use a `rowHeight` of about 48 for two lines. |
| `CellLines` | A text with a `caption` under it. |
| `CellLink` | A link in the color of the text, which calls `onOpen`, or goes to its `href`. |
| `alignEndColumn` | Aligns a column of amounts, e.g. `{ ...alignEndColumn, field: "revenue" }`. |

Plugins need the grid to be ready. Wait for `initAsync` to add one to a grid with a preset, e.g. to [expand its rows](row-details.md):

```tsx
const grid = new ClientGrid<Order>({ ...ClientGridPresets.card, element: host, idProperty: "id", columns, items });
void grid.initAsync().then(() => new RowDetailsMixin({ grid, render: order => <div>{order.address}</div> }));
```

For rows that come from a service page by page, use an [EntityGrid](../../grids/creating-grids.md).

## Samples

- **Samples / Page Elements / Components** has an example of each component. Their sources are in the `UIElements/Components` folder of the
  *Advanced Samples*, one small file for each.
- The *Northwind* pages of the *Advanced Samples* are built with them: customers, categories, suppliers, regions and shippers. Their sources
  are in the `NorthwindPro` folder.
