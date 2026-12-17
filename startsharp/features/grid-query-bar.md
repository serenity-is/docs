# Grid Query Bar

The query bar replaces the quick search of a grid with one input that both searches and filters. Users type words to
search, as before, and conditions on the columns, e.g.:

```
customer = "Ernst Handel" and status = "Not Shipped" berlin
```

As they type, it suggests the fields, then the operators of the field, then its values, which it reads from the list
service of the grid:

<video alt="Typing a query in the query bar of the Orders grid, with the values of the Status field suggested" controls preload="metadata" poster="img/grid-query-bar-poster.webp" data-scene="img/grid-query-bar.scene.json">
  <source src="img/grid-query-bar.mp4" type="video/mp4" />
</video>

It is the `GridQueryBarMixin` of Pro.Extensions. The StartSharp template uses it for the main grid of every page, and
`ProOrderGrid.tsx` of the Northwind sample shows its options.

## Adding It to Grids

The template enables it in `Modules/Common/script-init/autoregister-init.ts`, for the entity grids that `gridPageInit`
creates, which are in the `#GridDiv` element of their pages. The grids in dialogs, panels and editors keep their quick
search, as they have less room:

```ts
GridQueryBarMixin.enableAutoRegister(args => {
    if (!shouldAutoRegister(args)) return;

    args.cancel = args.dataGrid.domNode?.id !== "GridDiv";
});
```

These grids are left out automatically:

- a grid without a quick search, e.g. one whose service can't search,
- a grid whose quick search has a list of fields, see `getQuickSearchFields`,
- a grid that handles its quick search itself, e.g. one that searches its rows in the browser.

A grid sets its options in its `autoRegisteringPlugin` method, or keeps its quick search by cancelling it:

```ts
protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
    super.autoRegisteringPlugin(args);
    if (args.pluginType === GridQueryBarMixin)
        args.cancel = true; // or e.g. args.options.quickFilters = "pinned"
}
```

To add it to any other grid, create it in the `afterInit` method of the grid:

```ts
import { GridQueryBarMixin } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {

    protected override afterInit() {
        super.afterInit();
        new GridQueryBarMixin({ grid: this });
    }
}
```

The bar takes the place of the quick search input in the toolbar, or comes first in it when the grid has none. It fills
the room the buttons of the toolbar leave in its row, and the quick filters are in a row of their own below it, see
[Quick Filters Beside the Bar](#quick-filters-beside-the-bar) to change that. The quick filters keep working, and the
list shows the rows that match them and the query. The header filters and the filter dialog are replaced by the query,
as [Filter Dialog and Header Filters](#filter-dialog-and-header-filters) tells.

The bar needs a grid with a list service: the conditions are sent to it as `Criteria`, and the values are read from
it. A grid of local data, or a service that ignores the criteria of its request, e.g. one of a stored procedure, doesn't
apply them.

## The Language

| Text | Means |
| --- | --- |
| `berlin` | Search for the word, as the quick search does. Words are searched together, and together with the conditions. |
| `"ernst handel"` | Search for the words as one text. |
| `ship_country = Germany` | The field is the value. `:` means the same, e.g. `country: Germany`. |
| `ship_country != Germany` | The field is not the value, or has no value. |
| `customer ~ ernst` | The text of the field contains the value. `!~` doesn't contain it. |
| `total > 1000` | Also `>=`, `<` and `<=`, for numbers and dates. |
| `ship_country in (Germany, France)` | The field is one of the values. `not in (...)` is none of them. |
| `shipped = empty` | The field has no value. `!= empty` has one. |
| `a and b`, `a b` | Both conditions. A space between them means `and`. |
| `a or b` | Either condition. |
| `not a` | Not the condition. |
| `(a or b) and c` | Parentheses group conditions. |

Values with spaces or other signs are quoted with `"` or `'`. A quote inside them is doubled, e.g. `'O''Brien'`, or
written in the other quotes, `"O'Brien"`. Keywords, e.g. `and` or `empty`, are quoted to be read as values: `"and"`.

A text without any condition is searched as it is typed, as in the quick search, so `O'Brien`, `Smith, John` or
`made in china` need no quotes.

Fields are named after the titles of their columns, in lowercase, with `_` for spaces: the **Order Date** column is
`order_date`. The names of their properties work too, e.g. `OrderDate`. Letters with accents match their plain letters.

### Values

- **Numbers** are written as the culture of the user writes them, e.g. `1,500.25` or `1.500,25`. A saved query has them
  with a `.` as the decimal separator. Where the culture would read such a number as another one, it has a `#` before it,
  e.g. `#1.125`, which is the same number in any culture.
- **Dates** are `2026-10-15`, a month `2026-10`, or a year `2026`. A date in the format of the culture of the user works
  too.
- **Periods** are `today`, `yesterday`, `tomorrow`, `today-7`, `today+30`, and `this_`, `last_` or `next_` with `week`,
  `month`, `quarter` or `year`. `last_45_days` and `last_6_months` take any number, and include the current day or
  month. They can be typed with spaces, e.g. `order_date = last 45 days`, and are the same days as the ranges of the
  `DateRangeEditor`, whose short names work as well, e.g. `lq` for the last quarter.
- A date matches the whole day, a period all its days: `order_date = this_month` are the orders of this month, and
  `order_date > this_month` the ones after it.
- **Booleans** are `true`, `false`, `yes`, `no`, `1` and `0`, and the words of the language of the user.
- **Enums** take the names of their members, e.g. `NotShipped`, or their texts, e.g. `"Not Shipped"`.

## Fields of Other Tables

A column that shows a field of another table, e.g. the company name of the customer of an order, is filtered by the ID
of the record when it has one, as the quick filters and the filter dialog do. Users still type the name:

```
customer = "Ernst Handel"
```

The bar asks the list service for the IDs of the customers named so, and filters the list by `CustomerID`. When a name
was picked from the suggestions, its ID came with it, so there is no other request. Two customers with the same name
both match. A name that no customer has is an error.

`~` compares the names, e.g. `customer ~ ernst`, and doesn't need the IDs.

The ID of a record can also be typed with a `#`, e.g. `customer = #ERNSH`. A key that reads as a number, but is a text,
is quoted: `#"00123"`.

The column needs a `filteringIdField`, which Serenity sets for fields of other tables that have a lookup or a service
lookup editor, e.g. `[LookupEditor]`, as the filter dialog uses it too.

## Errors

The bar shows the error of a query under the toolbar, e.g. an unknown field or a value of the wrong type. The list keeps
showing the rows of the last query that was valid:

<video alt="The query bar with a wrong value of the Status field, and its error under the toolbar" controls preload="metadata" poster="img/grid-query-error-poster.webp" data-scene="img/grid-query-error.scene.json">
  <source src="img/grid-query-error.mp4" type="video/mp4" />
</video>

For a mistyped field, it offers the field that it meant, e.g. **Use customer**.

Names of other tables are not looked up while the user types, as the last one may not be complete yet. They are looked
up with Enter, with Tab on a suggestion, and when the bar loses the focus.

## Keys

| Key | Does |
| --- | --- |
| `↑` `↓` | Choose a suggestion. |
| `Tab` | Take the highlighted suggestion, the first one unless the user chose another. `→` at the end of the text does the same. |
| `Enter` | Apply the text, or take the suggestion the user chose with the arrows. |
| `Esc` | Close the suggestions, or clear the text when they are closed. |
| `Shift+Delete` | Delete the saved query the user chose with the arrows. |

Inside an `in (...)` list, the values are suggested with check boxes, the ones in the list checked. Picking a value
adds it with its comma and closes the list, e.g. `status in (Shipped, "Not Shipped")`, and picking a checked one removes
it. The list of the grid follows each pick, and the suggestions stay open for another. `Enter`, or typing `)`, steps out
of the list.

The text is also applied when the user stops typing, after half a second. A word that may be the start of a field name
waits a little longer, and the name of a field alone waits for `Enter`, so the list doesn't search for it meanwhile. The `?` button shows the help, with the
fields of the grid; clicking a field adds it to the text.

## Building Conditions

When the bar is empty, its list offers:

- **Quick filters**: the presets of the grid, see the `presets` option, and a chip for each quick filter of the grid,
  e.g. **Customer…**, which opens its editor.
- **Filter by**: the fields of the grid. Picking one opens a small builder with the field, an operator and a value.
  The list of a field that has one, e.g. the customers, opens by itself. **Add** writes the condition into the text,
  joined with `and`, e.g. `total > 1000 and customer = "Ernst Handel"`.

The queries that the user saved are between them, see [Saving Queries with a Name](#saving-queries-with-a-name).

After a complete query, the list offers the same under its other suggestions. A preset or a field then adds its condition
to the query, and the presets that are in the query already are left out.

While a word is typed, the list finds these by their names, after the fields:

- **Filter by** lists the fields that match the word, e.g. **Customer** for `cust`, and **Add a condition…** comes after
  the operators of a field. The condition replaces the word, and the text stays as it is if the builder is cancelled.
- The presets and the quick filters that match it are shown as chips, e.g. **Contains Product in Details…** for `prod`.
  The quick filters of the fields are left out, as **Filter by** has them.

The operators depend on the kind of the field:

| Kind | Operators | Value |
| --- | --- | --- |
| Date | is, is between, in the last, before, after, on or before, on or after, is not, is empty, is not empty | A date picker, or a period: Today, Yesterday, this or last week, month, quarter or year, and the last 7 days, 30 days or 12 months |
| Number | equals, does not equal, greater than, greater than or equal, less than, less than or equal, between, is empty, is not empty | A number, or two for between |
| List, e.g. a lookup or an enum | is, is not, contains, does not contain, is empty, is not empty | The editor of the filter dialog, as a checklist of several values |
| Text | contains, does not contain, is, is not, is empty, is not empty | A text |
| Yes/no | is yes, is no, is empty, is not empty | None |

For example "Order Date is between" writes `order_date >= 2026-12-01 and order_date <= 2026-12-15`, "in the last 30
days" writes `order_date = last_30_days`, and "Customer is" with two customers checked writes
`customer in ("Alfreds Futterkiste", "Ana Trujillo Emparedados y helados")`.

A period applies with one click. For "is", the date can also be typed as in the `DateRangeEditor`: `last 45 days`, or two
dates with a dash between.

The builder only writes text: the user can change the condition in the bar later.

## Filter Dialog and Header Filters

The bar replaces the filter dialog of the grid: its button is hidden, and so is its bar while it has no lines. Lines
saved with the settings of the grid, before the bar was added, are turned into the query as the settings load, e.g.
`(OrderID < 100 or CustomerCompanyName = #ALFKI)`, and are removed from the settings. A line the query can't write,
e.g. one that compares the start of a text, stays a line of the filter dialog, and its bar is shown.

To keep the filter dialog, set the `filterDialog` option to true. The grid then has its filter button and bar as before,
its saved lines stay as they are, and the list is filtered by both them and the query. To have it in all the grids with a
query bar, set the default, e.g. in `autoregister-init.ts`:

```ts
GridQueryBarMixin.defaults.filterDialog = true;
```

The other options can be set in `GridQueryBarMixin.defaults` too, and a grid can still set its own.

The header filters of dates and numbers have the same operators, periods and editors as the builder, see
[Header Filters of Dates and Numbers](#header-filters-of-dates-and-numbers), and replace the conditions of the query on
their field. They show a condition of the text when they open, unless it is one they don't have, e.g. three
comparisons, which they add theirs to. **Clear** removes all the conditions on the field.

Any other header filter writes its condition into the text when the user clicks OK, e.g. `ship_country in (Austria, Germany)`,
replacing the ones of the query that it wrote. When more than 20 values are checked, and fewer are unchecked, it
writes the unchecked ones instead, e.g. `ship_city not in (Graz, empty)`, where `empty` is the null value. As the text
changes, the checks of the header filters follow its conditions, and removing a condition clears the filter of its
column. The values a header filter lists leave out the conditions on its own field, so the user can check the values
that are filtered out.

A filter of more than 100 values, on both sides, or of values that can't be written, e.g. dates with times, stays a
filter of the header, outside the text, as before the bar. The bar shows it as a marker beside the text, e.g.
**No.: 399 values**, whose × button clears it.

### Header Filters of Dates and Numbers

The header filters of the date and number columns open with a condition, instead of the list of their values, in all the
grids that have them, with or without the query bar:

<video alt="The header filter of the Order Date column, picking Last Year, and the text of the query" controls preload="metadata" poster="img/grid-query-header-poster.webp" data-scene="img/grid-query-header.scene.json">
  <source src="img/grid-query-header.mp4" type="video/mp4" />
</video>

**Pick values** shows the values to check, as before. Without the query bar, the condition is added to the criteria of the
list request, and is not saved with the settings of the grid, as the other header filters are not. The hint of the filter
button tells it, e.g. "Order Date is Last 30 Days".

The grids that filter in the browser, which have no paging, only have the values. To turn the conditions off for other
grids, set the `useConditions` option of `HeaderFiltersMixin` to false, e.g. in `autoregister-init.ts`:

```ts
HeaderFiltersMixin.enableAutoRegister(args => {
    if (!shouldAutoRegister(args)) return;
    args.options.useConditions = false;
});
```

## Saving Queries with a Name

**Save this query…**, at the end of the list, asks for a name and saves the query in the bar. It is shown while the query
is applied, and is not saved yet.

<video alt="The list of the empty query bar, with the quick filters, a saved query and the fields" controls preload="metadata" poster="img/grid-query-saved-poster.webp" data-scene="img/grid-query-saved.scene.json">
  <source src="img/grid-query-saved.mp4" type="video/mp4" />
</video>

The list shows the saved queries with their conditions, and typing a part of a name finds it. Picking one replaces the
text. The bin button of a query, or `Shift+Delete` on it, deletes it after asking.

To change a saved query, pick it, edit the text, and save it again with the same name. The form starts with that name, and
its button is **Replace**.

The queries belong to the user and to the grid of a page. They are kept in the `UserPreferences` table, so they are there
in another browser too. The filters outside the text, e.g. the quick filters, are not saved with them.

Set `savedQueries` to false to turn them off, or give a storage to keep them somewhere else, e.g. only in the browser:

```ts
new GridQueryBarMixin({ grid: this, savedQueries: window.localStorage });
```

## The Settings of the Grid

The query is also saved in the settings of the grid, as the quick search and the filters are. It is saved with the names of
the properties and the IDs of the records, e.g.:

```
CustomerCompanyName = #ERNSH and ShippingState = #NotShipped
```

So a query works after a column is renamed, in another language, and after the name of the customer changes. The
settings also keep the names of the records, so the bar shows `customer = "Ernst Handel"` again without asking the
server.

`getQuery()` returns the query as it is saved, and `setQuery(text)` sets and applies one, e.g. for a link from another
page. It takes either form, and returns the error of the query, or `null`:

```ts
const error = await GridQueryBarMixin.tryGetInstance(grid).setQuery('customer = "Ernst Handel"');
```

## Showing Quick Filters When Needed

The bar offers every quick filter in its list, so a grid with many of them does not need to show them all. Pin the ones
that are used most:

```cs
[QuickFilter(Pinned = true)]
public string? CustomerCompanyName { get; set; }

[QuickFilter]
public string? EmployeeFullName { get; set; }
```

Then set the `quickFilters` option of the bar:

```ts
new GridQueryBarMixin({ grid: this, quickFilters: "pinned" });
```

The pinned filters are always shown. Another one is shown:

- while it has a value, also one from a link or the saved settings of the grid,
- when the user picks it from the list of the bar, e.g. **Employee…**, which also opens it. It is hidden again when
  the user leaves it without a value.

On a narrow screen, e.g. a phone, the pinned filters are hidden behind the **Filters** button too. The filters that have a
value are shown beside the button, so the button does not show their count.

## Quick Filters Beside the Bar

The bar has the row of the toolbar to itself by default, as queries get long. For a grid with a few quick filters, set
`fullWidth` to false to have them in the same row:

```ts
new GridQueryBarMixin({ grid: this, fullWidth: false });
```

They are in the row while they fit there with the buttons, and below it otherwise. This needs
`QuickFiltersBesideSearch.enable()`, which the StartSharp template calls in `quickfilters-init.ts`. The bar leaves them
room down to a width of `22em`, which the `--s-grid-query-bar-beside-width` CSS variable changes.

A breakpoint, e.g. `"md"`, gives the bar the whole row only on the screens that are narrower than it. It can be `"xs"`,
`"sm"`, `"md"`, `"lg"`, `"xl"`, `"xxl"`, or a width in pixels. `"xs"` is the same as `"sm"`.

## Options

| Option | Description |
| --- | --- |
| `grid` | The grid of the bar. |
| `fields` | A function that changes the fields, e.g. to leave some out, or to give one a shorter name. |
| `applyDelay` | How long the bar waits after typing before it applies the text, 500 ms by default. |
| `example` | An example condition for the help, e.g. `status = NotShipped`. |
| `filterDialog` | `true` keeps the filter dialog of the grid beside the query bar, `false` by default, see [Filter Dialog and Header Filters](#filter-dialog-and-header-filters). |
| `presets` | Queries the list offers as chips, e.g. `{ label: "Late", query: "ShippedDate = empty and RequiredDate < today" }`. Use the names of the properties, which are the same in every language. |
| `quickFilters` | `"all"` (default) shows all the quick filters. `"pinned"` shows only the pinned ones and the ones that are in use, see [Showing Quick Filters When Needed](#showing-quick-filters-when-needed). |
| `fullWidth` | `true` (default) gives the bar the row of the toolbar, `false` puts the quick filters beside it when they fit, and a breakpoint, e.g. `"md"`, is full width only below it, see [Quick Filters Beside the Bar](#quick-filters-beside-the-bar). |
| `savedQueries` | Whether users can save their queries with a name, `true` by default for users who are logged in, or the storage to keep them in. |

The fields are the columns of the grid that can be filtered: the ones with a property, which are not `notFilterable`,
and which the user may read. This gives a shorter name to a field, and leaves another out:

```ts
new GridQueryBarMixin({
    grid: this,
    fields: fields => {
        fields.find(f => f.name === "CustomerCompanyName").key = "cust";
        return fields.filter(f => f.name !== "Freight");
    }
});
```

## Texts

The texts of the bar are under `Controls.Pro.GridQueryBar.`, e.g. `Controls.Pro.GridQueryBar.Placeholder`. The keywords of
the language, the date words, and the names of the fields and enum members in saved queries stay the same in every
language, so a query can be shared.
