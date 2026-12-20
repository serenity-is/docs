# Infinite and Virtual Scrolling

A grid loads its rows page by page by default. StartSharp has two other views for grids with many rows:

| View | What the user sees | Use it when |
| --- | --- | --- |
| `InfiniteScrollView` | The next rows are loaded when the grid is scrolled near its end. | Users look at the first rows, and sometimes at a few more. |
| `VirtualScrollView` | The scrollbar covers all the records, and only the rows in view are loaded. | Users jump anywhere in a long list. |

![A grid whose scrollbar covers all matching rows while only the visible ones are loaded](../../release-notes/img/10.7.0/virtual-scroll.png)

Sorting, filtering, check boxes, row actions and expandable rows work with both. The *Infinite & Virtual Scroll* page under
*Samples / Grid Display* shows the same grid with each view.

## Using a View

Override the `createView` method of the grid class:

```ts
import { VirtualScrollView } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {
    // ...

    protected override createView(): any {
        return new VirtualScrollView<OrderRow>(this.getViewOptions());
    }
}
```

The pager stays, without its page buttons. It has the reload button, and tells which rows are in view, e.g. *1 to 20 of 500*.

## Infinite Scrolling

| Option | Default | Description |
| --- | --- | --- |
| `rowsPerPage` | 100 | How many rows are loaded at once. |
| `loadMoreThreshold` | 10 | How many rows before the last one the next ones are asked for. |
| `reloadLimit` | 1000 | How many of the loaded rows are loaded again when the grid is refreshed, e.g. after a row is edited. The scroll position is kept up to this many rows. |

Give them after the options of the grid:

```ts
return new InfiniteScrollView<OrderRow>({ ...this.getViewOptions(), loadMoreThreshold: 30 });
```

- The total count is only asked for with the first rows. Set `indeterminatePaging` to leave it out, when
  [counting the rows is slow](../../grids/remoteview.md#indeterminate-load-more-paging).
- It also works for a grid that is as high as its rows, e.g. on a phone. The next rows are loaded when the page is scrolled near its end.
- `hasMore` tells whether there are more rows, and `loadMore()` loads them.

## Virtual Scrolling

| Option | Default | Description |
| --- | --- | --- |
| `rowsPerPage` | 100 | How many rows are loaded at once. |
| `loadDelay` | 50 | How long to wait after the grid is scrolled before its rows are asked for, in milliseconds, so the places that are only passed are not loaded. 0 asks at once. |
| `maxLoadedRows` | 5000 | How many rows are kept. The farthest ones are released, and loaded again when they are scrolled to. It is never less than four times `rowsPerPage`. |

As the browser doesn't have all the rows, some things are different:

- **The server sorts, groups and totals.** Grouping needs a list handler that returns the groups, see
  [Aggregates and Grouping](../../services/list_request_handler.md#aggregates-and-grouping). Without one, the rows are not grouped.
- **Filter on the server.** A client side filter of the view has no effect.
- **A row may not be there.** `getItem(row)` returns `undefined` for a row that is not loaded, so check it in your own code.
  `ensureRows` loads the rows you need.
- **The grid needs a height.** A grid as high as its rows would have all of them in view, so it keeps a height of its own.

## See Also

- [RemoteView](../../grids/remoteview.md)
- [Creating and Configuring Grids](../../grids/creating-grids.md)
