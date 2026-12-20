# Favorite Views

A grid remembers its latest settings, e.g. the visible columns, their widths and the sort order, and restores them the next
time the page is opened. With favorite views, users also save those settings with a name, and return to them later. It is
useful e.g. for a set of columns and filters that is exported every month.

![Favorite Views](img/favorite-views.png)

A view also has what the other mixins save with the settings of the grid, e.g. the groups, the summaries, the query of the
[query bar](grid-query-bar.md), and whether the grid shows its table or its [cards](card-view-react.md).

## Adding It to a Grid

This one is not added to the grids by the template. Create the `FavoriteViewsMixin` in the grid that needs it:

```ts
import { EntityGrid, type SettingStorage } from "@serenity-is/corelib";
import { UserPreferenceStorage } from "@serenity-is/extensions";
import { FavoriteViewsMixin } from "@serenity-is/pro.extensions";

export class CustomerGrid extends EntityGrid<CustomerRow> {

    protected override initSleekGrid() {
        super.initSleekGrid();

        new FavoriteViewsMixin({ grid: this });
    }

    protected override getPersistenceStorage(): SettingStorage {
        return new UserPreferenceStorage();
    }
}
```

The views are kept in the storage that `getPersistenceStorage` returns, like the settings of the grid:

- `UserPreferenceStorage` keeps them in the database, in the preferences of the user, so they follow the user to another
  browser or computer.
- Without the override, the grid uses `DataGrid.defaultPersistenceStorage`, which the template sets to the local storage of
  the browser, so the views stay in that browser.

> Former versions spelled the method `getPersistanceStorage`. Use the new name when you touch such a grid.

## What Is Saved

A view has the parts of the settings that the grid persists. To leave some out, return them as `false` from the
`gridPersistenceFlags` method of the grid:

```ts
protected override gridPersistenceFlags() {
    return { quickFilters: false };
}
```

This also applies to the settings that the grid restores when its page is opened.

See the *Card View* page under *Samples / Grid Display* for a running example.
