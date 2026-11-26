# Grid Appearance

Grids take their colors from the theme's CSS variables (*tokens*), and a few switches turn parts of their look on or off. You can change them for every grid, or for a single grid, from your site CSS. You don't need to change the theme.

## Switches

Each switch is a CSS variable set to `1` (on) or `0` (off):

| Variable | What it shows | Class to turn it off |
|---|---|---|
| `--s-stripes` | a background on every other row (`--s-alt-row-bg`) | `slick-no-odd-even` |
| `--s-cell-borders` | the lines between rows (`--s-cell-border`) | `slick-no-cell-border` |
| `--s-header-chrome` | the header's background, top border, shadow, column separators and always visible menu buttons | `slick-no-header-chrome` |

Set a switch on `:root` for all grids, or on a grid for that grid only. A value set closer to the grid wins:

```css
/* stripes in every grid */
:root {
    --s-stripes: 1;
}

/* but not in the orders grid */
.s-OrderGrid {
    --s-stripes: 0;
}
```

Every grid has a `s-{ClassName}` class, like `s-OrderGrid` for `OrderGrid`, and a `s-{Module}-{ClassName}` class, like `s-Northwind-OrderGrid`, for when two grids share a name.

A switch you don't set comes from the theme. The Carbon theme and the themes based on it have no stripes. Azure, Cosmos, Glassy and Serene have them. All themes show cell borders and header chrome. Themes set their choice with `--s-stripes-default`, `--s-cell-borders-default` and `--s-header-chrome-default`, so a value you set for the switch itself always wins over the theme.

Hidden lines and backgrounds are transparent, not removed, so rows and headers keep their sizes when you turn them off.

> `--s-header-chrome` only changes StartSharp grids. Serene's grid headers don't have this chrome to begin with.

### Plain Tables

The `slick-plain-table` class turns all three off, so the grid looks like a plain table. It keeps the header's bottom line, the sort indicators, the row hover, and the menu button, which shows when the mouse is over a column header. To set it for a grid class, use the `GridStyle` flags below.

You can also set the switches in CSS, which lets you keep one of them, like the lines between the rows:

```css
.s-ProductGrid {
    --s-stripes: 0;
    --s-cell-borders: 1;
    --s-header-chrome: 0;
}
```

### Grid Style

`GridStyle` is a flags enum of what a grid hides of the look its theme gives to grids. A grid has no style by default, so it looks as the theme says:

| Member | Value | Hides |
|---|---|---|
| `NoStripes` | 1 | the stripes (a change only for themes that have them) |
| `NoCellBorders` | 2 | the lines between the rows |
| `NoHeaderChrome` | 4 | the header's background, top border, shadow, column separators and always visible menu buttons |
| `Lines` | 5 | `NoStripes` and `NoHeaderChrome`: a plain header with lines between the rows |
| `Plain` | 7 | all three |

`Lines` and `Plain` are only shortcuts for combinations of the others. A style can only hide what a theme shows, never show what it doesn't, so a grid in a theme without stripes looks the same with or without `NoStripes`. Use `--s-stripes: 1` for that.

A grid class returns its style from `getInitialGridStyle()`, which `DataGrid` calls while the grid is created:

```ts
import { EntityGrid, GridStyle } from "@serenity-is/corelib";

export class ProductGrid extends EntityGrid<ProductRow> {
    protected override getInitialGridStyle() {
        return GridStyle.Lines;
    }
}
```

`getInitialGridStyle()` can use the grid's options, and `setGridStyle(style)` changes the style of a grid that is already created. Both add or remove the `slick-no-odd-even`, `slick-no-cell-border` and `slick-no-header-chrome` classes, so a grid's style is the same as its classes: you can also add them to the element yourself.

The table widget of StartSharp dashboards has a *Table Style* option with the same members, as a multi-select. Choose *Lines* or *Plain*, or combine the `No ...` members, and leave it empty to look like the other grids of the theme.

The `slick-hide-header` class hides the header row altogether. The check tree editor uses it together with `slick-no-odd-even` and `slick-no-cell-border`.

## Colors

These tokens set the colors of grids. Themes set most of them, and you can override them on `:root`, on `:root.theme-{id}` for a theme, or on a grid:

| Variable | Used for |
|---|---|
| `--s-alt-row-bg` | the background of every other row, when stripes are on |
| `--s-cell-border` | the lines between rows, when cell borders are on |
| `--s-row-hover-bg` | a tint over the row under the mouse (StartSharp themes; no hover tint when not set) |
| `--s-row-active-bg` | the row of the active cell |
| `--s-cell-active-bg` | the active cell |
| `--s-column-header` | header text |
| `--s-column-header-bg` | header background |
| `--s-column-header-border` | header lines |
| `--s-column-header-hover-bg` | the header column under the mouse |
| `--s-group-row-bg` | group header rows, when grouping |
| `--s-group-totals-bg`, `--s-group-totals-border`, `--s-group-totals-text` | group totals rows |

Some of them are optional and have no value by default. The comments in `tokens.css` of `Serenity.Extensions` list every token with its default.

## Grouped Rows

When a grid is grouped, group header rows have their own background (`--s-group-row-bg`) and no stripe. The rows of each group are striped from the group header, so the first row of every group has the same style as the first row of the grid.
