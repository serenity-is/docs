# Page Components

Some pages are more than a grid: an overview with a few figures, a chart, and the details of the selected record. StartSharp has
small components for such pages, so you don't write the HTML and CSS of a card, a badge or an empty list each time.

![The customers page of the Northwind samples](../../release-notes/img/10.8.0/northwind-customers.png)

They are functions that return an element, and work in the TSX of any widget, dialog or page. They follow the theme of
the user, including the dark ones.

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
| `Card` | A card with a title, a subtitle and an action in its header. |
| `Split` | A main column, and a narrower `side` column where there is room. |
| `EmptyState` | An icon, a title and a hint for a list that has nothing to show. |
| `LoadingState` | A placeholder while something loads. |
| `Segmented` | A row of buttons, one of which is on, e.g. the view of a page. |

**Figures and charts**

| Component | What it shows |
| --- | --- |
| `Kpi` | A key figure in a tile, with how it changed. |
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
| `KeyValues` | Labels and values in two columns, e.g. an address. |
| `Person` | An avatar with a name and a line under it. |
| `InitialsAvatar`, `IconAvatar` | Only the avatar, with initials or an icon. |
| `StatusTracker` | The steps a record goes through, e.g. created, shipped, delivered. |
| `ValueChange` | An old and a new value, e.g. in a preview of a change. |
| `Icon` | An icon that screen readers skip. |

- Components with a `tone` take `"ok"`, `"warn"`, `"danger"`, `"info"` or `"muted"`.
- Avatars take a `colorKey`, e.g. the ID of the record, so the same record has the same color everywhere.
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

For rows that come from a service page by page, use an [EntityGrid](../../grids/creating-grids.md).

## Samples

The *Northwind* pages of the *Advanced Samples* are built with these components: customers, categories, suppliers,
regions and shippers. Their sources are in the `NorthwindPro` folder.
