# Creating and Configuring Grids

This page shows how to create grids in a Serene/StartSharp application and how to configure them. There are two kinds of grids:

- **EntityGrid** — the common case, bound to a row/entity with CRUD dialogs, routing, and service integration.
- **DataGrid** — the base grid, used directly for grids that don't follow the standard entity CRUD pattern.

## Creating an EntityGrid

A typical generated grid extends `EntityGrid` and overrides a few methods to wire up its columns, dialog, row, and service:

```ts
import { EntityGrid } from "@serenity-is/corelib";
import { RoleColumns, RoleRow, RoleService } from "../../ServerTypes/Administration";
import { RoleDialog } from "./RoleDialog";

export class RoleGrid extends EntityGrid<RoleRow> {
    protected override getColumnsKey() { return RoleColumns.columnsKey; }
    protected override getDialogType() { return RoleDialog; }
    protected override getRowDefinition() { return RoleRow; }
    protected override getService() { return RoleService.baseUrl; }
}
```

The key methods:

| Method | Purpose |
| --- | --- |
| `getColumnsKey()` | The columns script key (e.g. `RoleColumns.columnsKey`). |
| `getDialogType()` | The dialog class opened for add/edit. |
| `getRowDefinition()` | The row class (provides id property, local text prefix, etc.). |
| `getService()` | The service base URL (e.g. `RoleService.baseUrl`). |
| `getIdProperty()` | The id field name (defaults to the row's id property). |
| `getIsActiveProperty()` | The is-active field name (for soft-delete grids). |
| `getLocalTextPrefix()` | The local text prefix for the grid. |

## Registering the Grid

Grids are registered with `registerClass` so they can be looked up by key:

```ts
export class RoleGrid extends EntityGrid<RoleRow> {
    static override[Symbol.typeInfo] = this.registerClass(nsAdministration);
    // ...
}
```

See [Type Registration](../framework/ui/type-registration.md) for details.

## Creating a Standalone DataGrid

When a grid doesn't follow the standard entity CRUD pattern, extend `DataGrid` directly. The `PermissionCheckEditor` in the template is a good example — it's a tree grid of permission keys that loads data from a remote data script rather than a list service:

```ts
export class PermissionCheckEditor<P extends PermissionCheckEditorOptions = PermissionCheckEditorOptions>
    extends DataGrid<PermissionCheckItem, P> {

    static override[Symbol.typeInfo] = this.registerEditor(nsAdministration, [IGetEditValue, ISetEditValue]);

    protected override getIdProperty() { return "Key"; }

    protected override getGridCanLoad() {
        return false; // don't load from a list service
    }

    protected override getButtons(): ToolButton[] {
        return [];
    }
}
```

Because it doesn't load from a service, it overrides `getGridCanLoad()` to return `false` and populates the view manually with `this.view.setItems(...)`.

## Configuring Columns

Columns come from the columns script (a `PropertyItem[]`), converted to SleekGrid columns by `createColumns()`. You can customize columns by overriding `createColumns()`:

```tsx
protected override createColumns() {
    const columns = new UserColumns(super.createColumns());

    columns.Email && (columns.Email.format = ctx => ctx.value ?
        <a href={`mailto:${ctx.value}`}>{ctx.value}</a> : "");

    return columns.valueOf();
}
```

This example wraps a column of a user grid in a custom formatter using JSX.

## Configuring the Toolbar

Override `getButtons()` to add toolbar buttons:

```ts
protected override getButtons(): ToolButton[] {
    return [
        {
            title: "My Action",
            cssClass: "my-action-button",
            onClick: () => { /* ... */ }
        }
    ];
}
```

## Configuring Quick Filters

Quick filters are derived from columns marked with `quickFilter: true` in the columns script. Override `getQuickFilters()` to customize them, or `createQuickFilters()` to build them manually.

## Configuring Sorting and Paging

- `getDefaultSortBy()` — the default sort order (e.g. `["Name"]` or `["Name desc"]`).
- `usePager()` — return `true` to show a pager (EntityGrid does this by default).
- `getViewOptions()` — configures the `RemoteView` (id field, sort, rows per page). `rowsPerPage` is the page size, or the
  number of rows a request asks for at once for a view that loads its rows as they are scrolled, so it is not reduced on a
  narrow screen for such a view.
- On a screen narrower than 768 pixels, the page of a `responsive-height` grid shrinks to 20 rows, as the grid is as high as
  its rows there and the page scrolls. It is done in `DataGrid.createView`, so it applies only to the default `RemoteView`
  and not to a view of your own.

A column is sortable by default only if it has a `field`. If you sort a column without one yourself, set `sortable: true` for it.

## Configuring Grid Options

Override `getSlickOptions()` to customize the underlying SleekGrid options:

```ts
protected override getSlickOptions() {
    const opt = super.getSlickOptions();
    opt.rowHeight = 40;
    opt.forceFitColumns = true;
    return opt;
}
```

Some options are set globally (in a script init file) or in `getSlickOptions()`:

- `autoHeight` in `getSlickOptions()` — makes a grid as tall as its rows instead of scrolling them. A grid with the
  `responsive-height` class also gets it on a narrow screen; the layout only turns *that* off again, so an `autoHeight` the
  grid asks for in its options is kept.
- `useNarrowAutoHeight()` — override it to decide which grids are as high as their rows on a narrow screen, instead of the
  `responsive-height` class (the default). A view that can't be auto-heighted, e.g. one that keeps a row for each row of the
  server and loads the rows in the viewport, says so with `supportsAutoHeight = false`, as all its rows would be in view and
  loaded. Such a grid gets the `s-narrow-fixed-height` class instead, which gives it a height of its own
  (`--s-narrow-grid-offset` less than the screen), so it scrolls.
- `DataGrid.defaultOptions.editLinks` — `"all"` (the default) makes each column with an `[EditLink]` a link to its record,
  while `"primary"` makes only the first visible one a link and shows the others as *quiet* links, which look like the text of
  their cell until the row is hovered or the link has the focus. A column's `EditLink` attribute can override it with
  `Quiet`, and `getPrimaryEditLinkColumn(columns)` picks the primary one in code.
- `forceFitColumns` / `forceFitLimits` in `getSlickOptions()` — `forceFitColumns` fits the columns to the width of the grid.
  On its own, it shrinks them down to their minimum width, so they can become unreadable on a narrow screen, and the
  fitted widths replace the widths of the columns. `forceFitLimits` bounds it: `minRatio` / `minWidth` give how far a column
  may shrink (`minRatio: 1` never shrinks it, so the grid scrolls instead), `maxRatio` / `maxWidth` how far it may grow, and
  `minGridWidth`, pixels or a breakpoint name like `"md"`, turns fitting off while the grid is narrower. Set `minFitWidth`
  of a column to keep fitting from shrinking it below a width, e.g. the one its values need. Unlike `minWidth`, the user
  can still resize such a column narrower. `setColumnBaseWidth(column, width)` sets the width fitting starts from for
  a column, also when that width is the one the last fitting gave; call `columnsResized` of the grid after setting
  widths. In a Pro.Extensions grid, `AutoColumnWidthMixin.measureColumn(column)` returns the width a column's contents
  need, e.g. for its `minFitWidth`. The filter and menu buttons of the headers don't count while they are only shown on
  hover, unless the `ignoreHoverButtons` option of the mixin is `false`. With limits, each
  fitting starts from the width a column had before it (`getColumnBaseWidth(column)`), a resized column keeps its width
  while the others fit around it, and the header menu of the Pro grids has a *Fit Columns to View* toggle (the `fitColumns`
  option of `HeaderMenuPlugin`), whose choice is saved with the settings of the grid. StartSharp sets
  `gridDefaults.forceFitLimits` for the whole site in `script-init/sleekgrid-init.ts`; a grid that must be exactly as
  wide as its place, e.g. an editor in a dialog, sets `forceFitLimits = "none"` to fit the classic way.
  See [Which Columns Shrink and Grow First](#which-columns-shrink-and-grow-first) for the order.

```ts
protected override getSlickOptions() {
    const opt = super.getSlickOptions();
    // grow the columns up to twice their widths to fill the grid, but never shrink them
    opt.forceFitColumns = true;
    opt.forceFitLimits = { minRatio: 1, maxRatio: 2 };
    return opt;
}
```

- `enableCellNavigation: "row"` in `getSlickOptions()` — turns on the row cursor, for a list whose rows open a dialog, see
  [Selection and Row Operations](selection.md#row-cursor).
- `DataGrid.defaultOptions.indentDataRows` / `displayTotalsRow` — indent the data rows of a grouped grid under their group
  rows, and choose whether the group totals are on a row of their own, on the group row, or not shown, see
  [DataGrid Architecture](architecture.md#grouping).

```ts
DataGrid.defaultOptions.editLinks = "primary";
```

### Which Columns Shrink and Grow First

With `forceFitLimits`, the columns change in turns, so that a long text gives way before a date is cut:

- *Flexible* columns, the texts, shrink first. The widest ones go down to a common width, so the short ones stay as they are
  while the long ones have room to give. Then the ones whose width is set in code shrink, down to `minExplicitRatio`.
- *Rigid* columns, which are dates, numbers, check boxes and enums, shrink last, and not below what their values need.
- To fill a wide grid, the flexible columns grow first, up to `maxRatio`, and then the rigid ones, up to `maxRigidRatio`.

If the columns still don't fit, the grid scrolls. Use the `Width` attribute for a column that should behave differently:

```csharp
[Width(200, Fit = ColumnFit.Flexible)]  // shrinks with the other texts, though its width is set
public string? Notes { get; set; }

[Width(0, Fit = ColumnFit.Rigid)]       // 0 keeps the default width
public string? ProductCode { get; set; }

[Width(300, MinRatio = 0.5, MaxRatio = 4)]  // its own limits, instead of the ones of the grid
public string? Description { get; set; }
```

The ratios of a column are for the width that is set with them, also after the column is auto sized. `Description` above shrinks down to 150px
and grows up to 1200px, whatever its contents are. With `Width(0, ...)`, they are for its current width. The ratios of the grid always are.

`ColumnFit.Manual` keeps the width of the column, also when the columns are sized automatically, but users can still resize it, unlike with `[FixedWidth]`.
It also works in a grid without `forceFitLimits`, while the other options and the ratios need it.

A `Min` or `Max` also wins over the limits of the grid: a column with `[Width(200, Min = 50, Max = 800)]` can shrink down to
50px and grow up to 800px. If the column has a ratio of its own too, the stricter of the two applies. Users can't resize a column beyond its `Min` and `Max` either, while the ratios are only for fitting.

For columns defined in TypeScript, set `fit` (`"flexible"`, `"rigid"` or `"manual"`), `minFitRatio` and `maxFitRatio`. Set
`explicitWidth` to the same value as `width` to have it treated like a `Width` attribute, and `minWidthSet` to `true` for a
`minWidth` that should be used like its `Min`.

In StartSharp, `AutoColumnWidthMixin` measures the rigid columns once when the rows are loaded, as their default widths may be
less than they need. Set its `measureRigidColumns` option to `false` to turn that off.

## Refreshing the Grid

- `this.view.populate()` — reloads data from the server.
- `this.refresh()` — refreshes the grid.
- `this.view.setItems(items, true)` — replaces the items locally (used by standalone grids).

## See Also

- [DataGrid (API reference)](../api/js/corelib/classes/DataGrid.md) — the full `DataGrid` API.
- [EntityGrid (API reference)](../api/js/corelib/classes/EntityGrid.md) — the full `EntityGrid` API.
- [DataGrid Architecture](architecture.md) — how the grid stack fits together.
- [RemoteView and Data Management](remoteview.md) — the grid's data source.
- [EntityGrid CRUD](entitygrid-crud.md) — CRUD workflows with dialogs.
- [Type Registration](../framework/ui/type-registration.md) — registering grid types.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.